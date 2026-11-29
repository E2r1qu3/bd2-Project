# Guía para construir el API

El proyecto ya tiene la estructura y la configuración. Lo que falta lo escriben ustedes siguiendo estos pasos.

```
Api/PedidosRestaurantes.Api/
  PedidosRestaurantes.Api.csproj        ✅ listo (paquetes: SqlClient, Dapper, Swagger)
  Program.cs                            ✅ listo (arranque y configuración)
  Properties/launchSettings.json        ✅ listo (puerto 5080, abre /swagger)
  appsettings.json                      ✅ listo
  appsettings.Development.example.json  ✅ plantilla de la conexión
  Data/SqlExecutor.cs                   ✏️  Paso 2
  Models/LoginRequest.cs                ✅ ejemplo
  Models/...                            ✏️  Paso 3
  Controllers/AuthController.cs         ✏️  Paso 4
  Controllers/SedesController.cs        ✏️  Paso 5
```

## Cómo funciona

```
Swagger / App  ──HTTP + JSON──▶  Controller  ──▶  SqlExecutor  ──EXEC SP──▶  SQL Server
```

- El **Controller** recibe la petición y decide qué SP ejecutar.
- El **SqlExecutor** abre la conexión, ejecuta el SP y devuelve el resultado como objetos de C#.
- El API se conecta con **`login_api_pedidos`**, que solo puede ejecutar SP. Nunca hace `SELECT` directo a las tablas.

---

## Paso 1. Configurar la conexión

1. Verifiquen que tienen .NET instalado: `dotnet --version` (sirve 8, 9 o 10).
2. En `Api/PedidosRestaurantes.Api/`, copien `appsettings.Development.example.json` y renombren la copia a **`appsettings.Development.json`**.
3. Ajusten la cadena de conexión si hace falta:

| Compu | `Server=` |
|---|---|
| Mac con Docker | `localhost,1433` |
| Windows con SQL Server Developer | `localhost` |
| Windows con SQL Express | `localhost\SQLEXPRESS` |

La contraseña es la de `login_api_pedidos` que está en `Bd/PedidosRest.sql`.

`appsettings.Development.json` **no se sube a GitHub** (está en `.gitignore`), así cada uno tiene su propia conexión.

> **Windows:** SQL Server viene configurado solo con "Autenticación de Windows". Para que funcione `login_api_pedidos` hay que activar el modo mixto: en SSMS, clic derecho al servidor → **Properties → Security → SQL Server and Windows Authentication mode**, y reiniciar el servicio de SQL Server.

4. Prueben que arranca. En la terminal:

```bash
cd Api/PedidosRestaurantes.Api
dotnet run
```

Abran http://localhost:5080/swagger. Todavía no aparece ningún endpoint; eso es normal.

---

## Paso 2. `Data/SqlExecutor.cs`

Es la única clase que habla con SQL Server. Tiene tres partes con `TODO`.

**Constructor:** leer la cadena de conexión.
- `configuration.GetConnectionString("PedidosDb")` devuelve el texto de `appsettings.Development.json`.

**`QueryAsync<T>`:** ejecuta un SP que devuelve varias filas.
- Cambien la firma a `public async Task<IEnumerable<T>> QueryAsync<T>(...)`.
- Abran la conexión con `await using var connection = new SqlConnection(_connectionString);`
  El `using` cierra la conexión sola al terminar, aunque haya un error.
- Dapper agrega el método `QueryAsync<T>` a la conexión. Lo importante es indicar que es un SP:
  `commandType: CommandType.StoredProcedure`.

**`QuerySingleOrDefaultAsync<T>`:** igual, pero devuelve una sola fila o `null`.

**Cómo pasa Dapper los parámetros:** toma cada propiedad del objeto `parametros` y la manda como `@NombreDePropiedad`. Por eso los nombres tienen que ser iguales a los del SP:

```csharp
new { SedeId = 5 }                        // -> @SedeId = 5
new LoginRequest("a@b.cr", "Clave123!")   // -> @Correo = 'a@b.cr', @Contrasena = 'Clave123!'
```

---

## Paso 3. Modelos (`Models/`)

Un modelo es una clase con las mismas columnas que devuelve el SP (para respuestas) o los mismos parámetros que recibe (para peticiones). Usen `LoginRequest.cs` como ejemplo.

**Equivalencia de tipos SQL → C#**

| SQL Server | C# |
|---|---|
| `INT` | `int` |
| `BIGINT` | `long` |
| `TINYINT` | `byte` |
| `BIT` | `bool` |
| `DECIMAL(12,2)` | `decimal` |
| `NVARCHAR` / `VARCHAR` | `string` |
| `DATE`, `DATETIME2` | `DateTime` |
| `TIME` | `TimeSpan` |

Si la columna acepta `NULL`, agreguen `?` al tipo: `int?`, `string?`, `DateTime?`.

**Modelos que necesitan**

| Archivo | Para qué | Columnas o parámetros (miren el SP) |
|---|---|---|
| `UsuarioDto.cs` | Respuesta del login | Lo que devuelve el `SELECT` final de `seguridad.sp_Login` |
| `RegistroRequest.cs` | Cuerpo de `POST /api/auth/registro` | Parámetros de `seguridad.sp_RegistrarUsuario` |
| `SedeDto.cs` | Respuesta de sedes | Columnas de `core.sp_ObtenerSedes` |

---

## Paso 4. `Controllers/AuthController.cs`

### `POST /api/auth/login`

1. Recibe un `LoginRequest`.
2. Ejecuta `seguridad.sp_Login` con `_db.QuerySingleOrDefaultAsync<UsuarioDto>(...)`.
3. Devuelve `Ok(usuario)`.

**Errores:** cuando la contraseña está mal, el SP hace `THROW 50010`. En C# eso llega como una `SqlException` cuya propiedad `Number` es 50010. Se atrapa así:

```csharp
catch (SqlException ex) when (ex.Number == 50010)
{
    return Unauthorized(new { mensaje = ex.Message });
}
```

(Necesitan `using Microsoft.Data.SqlClient;` arriba del archivo.)

**Tabla de errores → respuesta HTTP**

| Número | Significa | Respuesta |
|---|---|---|
| 50010 | Correo o contraseña incorrectos | `Unauthorized(...)` → 401 |
| 50011 | Cuenta bloqueada | `StatusCode(423, ...)` → 423 Locked |
| 50001 | Correo ya registrado | `Conflict(...)` → 409 |
| 50002, 50003 | Datos inválidos | `BadRequest(...)` → 400 |

### `POST /api/auth/registro`

1. Recibe un `RegistroRequest`.
2. Ejecuta `seguridad.sp_RegistrarUsuario`. El SP devuelve una columna `UsuarioId`, así que pueden leerla con `QuerySingleOrDefaultAsync<int>(...)`.
3. Devuelve `Ok(new { usuarioId = id })`.
4. Atrapen 50001, 50002 y 50003 según la tabla.

---

## Paso 5. `Controllers/SedesController.cs` (archivo nuevo)

Copien la estructura de `AuthController` (atributos, constructor con `SqlExecutor`) con la ruta `api/sedes`.

| Endpoint | SP | Respuesta |
|---|---|---|
| `GET /api/sedes` | `core.sp_ObtenerSedes` | `Ok(lista)` |
| `GET /api/sedes/{id}` | `core.sp_ObtenerSedePorId` | `Ok(sede)`, o `NotFound()` si devuelve `null` |

Para el `{id}`: `[HttpGet("{id}")]` y el método recibe `int id`. Al SP se lo pasan como `new { SedeId = id }`.

**Reto opcional:** `GET /api/sedes/{id}/menu`. No existe un SP que devuelva el menú de una sede con nombres y precios, así que primero hay que escribirlo en SQL (`menu.sp_ObtenerMenuPorSede`): un `JOIN` entre `menu.ProductoSede`, `menu.Producto` y `menu.Categoria`, filtrando `Disponible = 1` y usando `ISNULL(PrecioSede, PrecioBase)` como precio.

---

## Paso 6. Probar en Swagger

```bash
cd Api/PedidosRestaurantes.Api
dotnet run
```

En http://localhost:5080/swagger, abran cada endpoint → **Try it out** → **Execute**.

| Prueba | Resultado esperado |
|---|---|
| Login con `admin@artesanos.cr` / `Prueba123!` | 200 con los datos del usuario |
| Login con contraseña equivocada | 401 |
| 5 logins equivocados seguidos y luego el correcto | 423 (cuenta bloqueada) |
| Registro con un correo que ya existe | 409 |
| `GET /api/sedes` | 200 con las 3 sedes de prueba |
| `GET /api/sedes/999` | 404 |

Para desbloquear la cuenta después de la prueba: `EXEC seguridad.sp_DesbloquearUsuario @UsuarioId = 2;`

**Evidencia de seguridad para el manual:** conéctense en VS Code con `login_api_pedidos` y ejecuten `SELECT * FROM seguridad.Usuario;`. Debe dar *"The SELECT permission was denied"*. Eso demuestra que el API solo puede ejecutar SP.

Guarden capturas de cada prueba: sirven para la guía de uso del API que pide el manual técnico.

---

## Errores comunes

| Error | Causa |
|---|---|
| `NotImplementedException` | Falta completar `SqlExecutor` (Paso 2) |
| `Login failed for user 'login_api_pedidos'` | Contraseña mal en `appsettings.Development.json`, la base no se creó, o (Windows) falta activar el modo mixto |
| `A network-related or instance-specific error` | SQL Server está apagado. En Mac: `docker start sqlserver-bd2` |
| `Could not find stored procedure` | Falta ejecutar los archivos de `Queries PA` |
| `The ConnectionString property has not been initialized` | No crearon `appsettings.Development.json` |
| `Falta Jwt:Clave en appsettings.Development.json` | Falta la sección `Jwt` con la `Clave` en `appsettings.Development.json` (ver el `.example.json`; mínimo 32 caracteres) |

---

## Seguridad: JWT y permisos por rol

`POST /api/auth/login` devuelve un `token`. En Swagger se pega en el botón **Authorize** (solo el token, sin la palabra Bearer) y desde ahí se manda en cada petición.

| Endpoint | Quién puede usarlo |
|---|---|
| `POST /api/auth/login` | Todos, sin token |
| `GET /api/sedes`, `GET /api/sedes/{id}`, `GET /api/sedes/{id}/menu` | Todos, sin token |
| `POST /api/auth/registro` | AdminPlataforma; AdminRestaurante solo para admins o empleados de su restaurante |
| `POST /api/restaurantes` | AdminPlataforma |
| `POST /api/pedidos` | Cliente, solo con su propio `clienteId` |
| `PUT /api/pedidos/{id}/estado` | EmpleadoSede (pedidos de su sede), AdminRestaurante (pedidos de su restaurante) |
| `POST /api/pedidos/{id}/cancelar` | Cliente (sus pedidos), EmpleadoSede, AdminRestaurante |
| `POST /api/pedidos/{id}/pago` | Cliente (sus pedidos), EmpleadoSede |

- Sin token, o con un token vencido o alterado: **401**.
- Con token, pero sin el rol o sin permiso sobre ese pedido: **403**.
- El `usuarioId` que queda en el historial y en los pagos se toma del token, no del body.

Usuarios de prueba (contraseña `Prueba123!`): `admin@pedidosrestaurantes.cr` (AdminPlataforma), `admin@artesanos.cr` (AdminRestaurante), `cocina.sanpedro@artesanos.cr` (EmpleadoSede de San Pedro), `maria.rodriguez@correo.cr` (Cliente 1).

---

## Endpoints CRUD (todos los stored procedures en Swagger)

Cada tabla tiene su controller en `Controllers/Crud/` con un endpoint por cada SP de `Queries PA/SP_<Tabla>.sql`. La ruta es el nombre de la tabla en minúscula y singular, para no chocar con los endpoints de negocio (que van en plural):

| Verbo | Ruta | SP |
|---|---|---|
| GET | `/api/<tabla>` | `sp_Obtener...` |
| GET | `/api/<tabla>/{id}` | `sp_Obtener<Tabla>PorId` |
| POST | `/api/<tabla>` | `sp_Insertar<Tabla>` |
| PUT | `/api/<tabla>/{id}` | `sp_Actualizar<Tabla>` |
| DELETE | `/api/<tabla>/{id}` | `sp_Eliminar<Tabla>` |

Las tablas con llave compuesta usan dos segmentos: `/api/productosede/{sedeId}/{productoId}` y `/api/detallepedido/{pedidoId}/{linea}`. Además: `GET /api/historialestadopedido/pedido/{pedidoId}`, `POST /api/usuario/{usuarioId}/desbloquear` y `POST /api/auth/cambiar-contrasena` (cualquier usuario con sesión, para su propia contraseña).

- Los CRUD son de administración: solo **AdminPlataforma** (`admin@pedidosrestaurantes.cr`).
- Errores: 404 si el registro no existe (54001), 409 si ya existe o choca con una llave foránea o regla CHECK, 400 si falta un dato o falla una validación del SP.
- Los modelos de los cuerpos están en `Models/Crud/` y se generaron a partir de los parámetros reales de cada SP.

---

## Paso 7. Subirlo

```bash
git add .
git commit -m "API: SqlExecutor, login, registro y sedes"
git push -u origin api-r2
```

Después abren el Pull Request en GitHub igual que la vez pasada.
