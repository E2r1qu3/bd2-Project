# PedidosRestaurantes

Proyecto del curso **Bases de Datos II**, Universidad Latina de Costa Rica.

Plataforma SaaS de pedidos para restaurantes sobre **SQL Server**. Cualquier restaurante se suscribe a un plan, registra sus sedes y su menú, y sus clientes hacen pedidos para comer en el local, retirar o recibir por express. Artesanos es el restaurante de ejemplo de los datos de prueba, pero el modelo sirve para cualquier restaurante.

El proyecto tiene dos partes:

- **Base de datos** (`PedidosRestaurantes`): 4 esquemas, 19 tablas, 104 stored procedures, transacciones explícitas, triggers, funciones, índices y seguridad por roles.
- **API** (ASP.NET Core 8 + Dapper): expone los 104 procedimientos por HTTP (las 5 acciones básicas de las 19 tablas más la lógica de negocio), con autenticación JWT y permisos por rol. Se prueba desde Swagger.

## Contenido

1. [Estructura del repositorio](#estructura-del-repositorio)
2. [Instalación de la base de datos](#instalación-de-la-base-de-datos)
3. [Modelo de datos](#modelo-de-datos)
4. [Seguridad en la base de datos](#seguridad-en-la-base-de-datos)
5. [Stored procedures](#stored-procedures)
6. [Transacciones y pruebas de rollback](#transacciones-y-pruebas-de-rollback)
7. [Triggers y funciones](#triggers-y-funciones)
8. [Índices y planes de ejecución](#índices-y-planes-de-ejecución)
9. [API](#api)
10. [Códigos de error](#códigos-de-error)
11. [Documentación adicional](#documentación-adicional)

---

## Estructura del repositorio

```
Bd/
  PedidosRest.sql              Crea la base, los esquemas, las tablas, los catálogos, los logins, usuarios y roles
  Datos_Prueba.sql             Datos de ejemplo: 2 restaurantes, 3 sedes, menú, clientes, usuarios y pedidos
Queries PA/
  SP_<Tabla>.sql               Un archivo por tabla (19) con su CRUD y sus SP de negocio
  R4_Indices.sql               Índices no agrupados para las consultas analizadas
  R4_Consultas.sql             Consultas usadas para obtener los planes de ejecución
  R4_Interpretacion_Planes.txt Análisis de los planes antes y después de los índices
Queries_Triggers_Funciones/
  Funciones/                   fn_PrecioProductoSede, fn_TotalVentasSede, fn_VentasPorSede
  Triggers/                    trg_HistorialEstadoPedido_SoloLectura, trg_Pedido_EstadoFinal
  Pruebas/                     Pruebas de cada función y trigger
  Capturas/                    Evidencia de las pruebas
  Guia_Instalación.md          Estados del pedido y guía de instalación de R4
Pruebas/
  Prueba_Pedido_Restaurante.sql  Pruebas de sp_CrearPedido y sp_RegistrarRestaurante
  Prueba_EstadoPedido.sql        Pruebas de sp_CambiarEstadoPedido, sp_CancelarPedido y el menú
  Prueba_Pago.sql                Pruebas de sp_RegistrarPago
R4_Crear_Indices.txt, R4_Planes_Antes.txt, R4_Planes_Despues.txt   Salidas de los planes de ejecución
Api/
  PedidosRestaurantes.Api/     Proyecto ASP.NET Core (Controllers, Models, Services, Data)
  GUIA_API.md                  Guía paso a paso del API, permisos y usuarios de prueba
GUIA_R3.md                     Reparto y especificación de la revisión 3
```

---

## Instalación de la base de datos

**Requisitos:** SQL Server 2019 o superior (Developer, Express o la imagen de Docker) y un usuario con rol `sysadmin`, por ejemplo `sa`. En Windows hay que activar el modo de autenticación mixto (SQL Server y Windows) para que el API pueda entrar con `login_api_pedidos`.

Ejecutar los scripts en este orden, cada uno completo:

| # | Script | Qué hace |
|---|---|---|
| 1 | `Bd/PedidosRest.sql` | Borra y vuelve a crear la base `PedidosRestaurantes` |
| 2 | Los 19 archivos `Queries PA/SP_*.sql` | Crea los 104 stored procedures (el orden entre ellos no importa) |
| 3 | `Bd/Datos_Prueba.sql` | Carga los datos de ejemplo |
| 4 | `Queries_Triggers_Funciones/Funciones/*.sql` y `Triggers/*.sql` | Crea las funciones y los triggers (van después de los datos para no bloquear la carga) |
| 5 | `Queries PA/R4_Indices.sql` | Crea los índices del análisis de R4 |

`PedidosRest.sql` borra la base si ya existe, así que sirve para empezar desde cero.

### Desde VS Code o SSMS

Abrir cada archivo, conectarse al servidor y ejecutarlo completo. La primera línea de cada script es `USE PedidosRestaurantes;`.

### Desde la terminal (Mac con Docker)

Con el contenedor de SQL Server encendido (`docker start <contenedor>`), desde la raíz del repositorio:

```bash
sq() { docker exec -i <contenedor> /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '<contraseña de sa>' -C -b -I; }
sq < Bd/PedidosRest.sql
for f in "Queries PA"/SP_*.sql; do sq < "$f" > /dev/null && echo "OK $f"; done
sq < Bd/Datos_Prueba.sql
for f in Queries_Triggers_Funciones/Funciones/*.sql Queries_Triggers_Funciones/Triggers/*.sql; do sq < "$f" > /dev/null && echo "OK $f"; done
sq < "Queries PA/R4_Indices.sql"
```

> **Importante:** la opción `-I` es obligatoria. `sqlcmd` arranca con `QUOTED_IDENTIFIER` apagado y `PedidosRest.sql` crea un índice que lo necesita encendido; sin `-I` el script se detiene a medias y la base queda incompleta. VS Code y SSMS ya lo traen encendido.

---

## Modelo de datos

La base se divide en cuatro esquemas:

| Esquema | Tablas |
|---|---|
| `core` | `PlanSuscripcion`, `Restaurante`, `Suscripcion`, `Sede` |
| `menu` | `Categoria`, `Producto`, `ProductoSede` (disponibilidad y precio por sede) |
| `ventas` | `Cliente`, `DireccionCliente`, `Modalidad`, `EstadoPedido`, `MetodoPago`, `Pedido`, `DetallePedido`, `HistorialEstadoPedido`, `Pago`, `Entrega` |
| `seguridad` | `Rol`, `Usuario` |

Decisiones de diseño:

- **Restricciones con nombre:** llaves primarias y foráneas, `CHECK`, `UNIQUE` y `DEFAULT` en todas las tablas.
- **Columnas calculadas persistidas:** `Pedido.Total` (subtotal + impuesto + envío) y `DetallePedido.Subtotal`.
- **Borrado lógico:** las tablas con `Activo`/`Activa` (planes, restaurantes, sedes, productos, direcciones y usuarios) no se borran: `Eliminar` las desactiva.
- **Bitácora:** `HistorialEstadoPedido` solo se consulta e inserta; un trigger impide modificarla o borrarla.
- **Ámbito de cada usuario:** la regla `CK_Usuario_Ambito` exige que cada rol tenga los datos que le corresponden (un empleado de sede tiene restaurante y sede; un cliente tiene `ClienteId`).
- **Estados del pedido:** 1 Pendiente → 2 Confirmado → 3 En preparación → 4 Listo → 5 En camino (solo express) → 6 Entregado. Desde cualquier estado no final se puede pasar a 7 Cancelado. Los estados 6 y 7 son finales.

---

## Seguridad en la base de datos

`PedidosRest.sql` crea cuatro logins, cada uno con su usuario y su rol, con el mínimo de permisos necesario:

| Login | Rol | Permisos |
|---|---|---|
| `login_api_pedidos` | `rol_api` | Solo `EXECUTE` sobre los 4 esquemas. No puede leer tablas directamente |
| `login_admin_pedidos` | `rol_administrador` | `SELECT`, `INSERT`, `UPDATE`, `DELETE` y `EXECUTE` |
| `login_reportes_pedidos` | `rol_reportes` | Solo `SELECT`, con `DENY` sobre el esquema `seguridad` |
| `login_dev_pedidos` | `rol_desarrollador` | Crear y modificar objetos y ver planes de ejecución (`SHOWPLAN`) |

El API usa `login_api_pedidos`: todo pasa por stored procedures. Si se conecta con ese login y ejecuta `SELECT * FROM seguridad.Usuario`, SQL Server responde *"The SELECT permission was denied"*.

**Contraseñas de la aplicación:** se guardan como `HASHBYTES('SHA2_512', contraseña + sal)` con una sal aleatoria de 32 bytes (`CRYPT_GEN_RANDOM`). La contraseña nunca se guarda, y dos usuarios con la misma contraseña tienen hashes distintos. Después de 5 intentos fallidos la cuenta se bloquea.

---

## Stored procedures

Hay **104 procedimientos**, uno o más archivos por tabla en `Queries PA/SP_<Tabla>.sql`. Cada procedimiento está en el esquema de su tabla, por ejemplo `core.sp_ObtenerSedes` o `ventas.sp_CrearPedido`.

**CRUD de cada tabla:** `sp_Obtener<Tablas>`, `sp_Obtener<Tabla>PorId`, `sp_Insertar<Tabla>`, `sp_Actualizar<Tabla>` y `sp_Eliminar<Tabla>`.

- Cada escritura va en una transacción (`BEGIN TRY` / `BEGIN TRANSACTION` / `COMMIT`, y `ROLLBACK` en el `CATCH`).
- Insertar devuelve el `Id` creado; Actualizar y Eliminar devuelven `FilasAfectadas`.
- Si el registro no existe lanzan el error 54001; si el identificador ya existe, el 54002.

**Lógica de negocio:**

| Archivo | Procedimiento | Qué hace |
|---|---|---|
| `SP_Usuario.sql` | `seguridad.sp_RegistrarUsuario` | Crea un usuario con hash y sal, validando correo, contraseña y ámbito del rol |
| | `seguridad.sp_Login` | Valida credenciales, cuenta intentos fallidos y bloquea a los 5 |
| | `seguridad.sp_CambiarContrasena` | Exige la contraseña actual y genera una sal nueva |
| | `seguridad.sp_DesbloquearUsuario` | Reinicia los intentos fallidos |
| `SP_Restaurante.sql` | `core.sp_RegistrarRestaurante` | Crea restaurante, suscripción y usuario administrador en una transacción |
| `SP_Pedido.sql` | `ventas.sp_CrearPedido` | Crea pedido, detalle e historial en una transacción; precio por sede, IVA 13 % y envío express |
| | `ventas.sp_CambiarEstadoPedido` | Cambia el estado, escribe el historial y actualiza la entrega |
| | `ventas.sp_CancelarPedido` | Cancela el pedido, reembolsa el pago aprobado y marca la entrega como fallida |
| `SP_Pago.sql` | `ventas.sp_RegistrarPago` | Registra el pago, confirma el pedido y escribe el historial |
| `SP_ProductoSede.sql` | `menu.sp_ObtenerMenuPorSede` | Menú disponible de una sede con el precio final |
| `SP_HistorialEstadoPedido.sql` | `ventas.sp_ObtenerHistorialPorPedido` | Historial de estados de un pedido |

---

## Transacciones y pruebas de rollback

Los procedimientos de negocio usan este patrón:

```sql
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    -- validaciones (THROW con su código)
    -- varias escrituras en distintas tablas
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
```

Si cualquier escritura falla, se deshace todo lo que ya se había escrito: el pedido se guarda completo o no se guarda. Para leer datos que luego se van a actualizar se usa `WITH (UPDLOCK)`, y así dos usuarios no pueden cambiar el mismo pedido al mismo tiempo.

Los archivos de `Pruebas/` demuestran cada transacción con tres tipos de prueba: un caso exitoso, una validación (error con su código) y un **rollback**, en el que el SP falla después de haber escrito y la prueba compara los conteos de antes y después (`ROLLBACK OK`).

| Archivo | Rollback que prueba |
|---|---|
| `Prueba_Pedido_Restaurante.sql` | Una línea con cantidad 0 falla al insertar el detalle: el pedido ya insertado se deshace. Un correo de admin repetido deshace el restaurante y la suscripción |
| `Prueba_Pago.sql` | Un usuario inexistente falla al escribir el historial: se deshacen el pago y el cambio de estado |
| `Prueba_EstadoPedido.sql` | Cambiar estado y cancelar con un usuario inexistente fallan al escribir el historial: el estado del pedido no cambia |

---

## Triggers y funciones

| Objeto | Tipo | Qué hace |
|---|---|---|
| `ventas.trg_HistorialEstadoPedido_SoloLectura` | Trigger `INSTEAD OF UPDATE, DELETE` | Impide modificar o borrar el historial (error 55001) |
| `ventas.trg_Pedido_EstadoFinal` | Trigger `AFTER UPDATE` | Un pedido Entregado o Cancelado ya no cambia de estado (error 55002) |
| `menu.fn_PrecioProductoSede` | Función escalar | Precio final de un producto en una sede (precio de la sede o, si no tiene, el precio base) |
| `ventas.fn_TotalVentasSede` | Función escalar | Total vendido por una sede en un rango de fechas, sin pedidos cancelados |
| `ventas.fn_VentasPorSede` | Función de tabla | Cantidad de pedidos y total por cada sede de un restaurante |

Las pruebas están en `Queries_Triggers_Funciones/Pruebas/` y las capturas en `Queries_Triggers_Funciones/Capturas/`.

---

## Índices y planes de ejecución

Se analizaron tres consultas frecuentes con `SET SHOWPLAN_XML ON` (`Queries PA/R4_Consultas.sql`), antes y después de crear tres índices no agrupados (`Queries PA/R4_Indices.sql`):

| Consulta | Índice | Resultado |
|---|---|---|
| Pagos de un pedido | `IX_Pago_PedidoId` | El optimizador mantuvo `Clustered Index Scan` |
| Historial de un pedido | `IX_HistorialEstadoPedido_PedidoId` | El optimizador mantuvo `Clustered Index Scan` |
| Pedidos de un cliente | `IX_Pedido_ClienteId` | Pasó a `Index Scan` sobre el índice nuevo + `Clustered Index Seek` |

Con tan pocas filas de prueba, recorrer la tabla completa le cuesta lo mismo al optimizador que usar el índice, por eso no siempre lo elige: crear un índice no garantiza que se use. Con volúmenes reales, los índices sobre `PedidoId` y `ClienteId` evitan recorrer las tablas completas. El análisis completo está en `Queries PA/R4_Interpretacion_Planes.txt` y las salidas de los planes en `R4_Planes_Antes.txt` y `R4_Planes_Despues.txt`.

---

## API

Proyecto ASP.NET Core 8 en `Api/PedidosRestaurantes.Api`, con Dapper y Microsoft.Data.SqlClient. Se conecta con `login_api_pedidos`, que solo puede ejecutar procedimientos.

| Carpeta | Contenido |
|---|---|
| `Controllers/` | Endpoints de negocio, y en `Crud/` un controller por tabla |
| `Models/` | Cuerpos de las peticiones (`...Request`) y respuestas (`...Dto`) |
| `Services/` | `JwtService` (token), `AccesoPedidos` (permisos sobre un pedido), `Roles`, `UsuarioActual` |
| `Data/SqlExecutor.cs` | Única clase que habla con SQL Server: ejecuta un SP y devuelve el resultado |

### Configuración y ejecución

1. Copiar `appsettings.Development.example.json` como **`appsettings.Development.json`**. Ese archivo no se sube a GitHub.
2. Ajustar la conexión y la clave del token:

   ```json
   {
     "ConnectionStrings": {
       "PedidosDb": "Server=localhost,1433;Database=PedidosRestaurantes;User Id=login_api_pedidos;Password=<contraseña de login_api_pedidos>;TrustServerCertificate=True;"
     },
     "Jwt": {
       "Clave": "un-texto-de-al-menos-32-caracteres"
     }
   }
   ```

   | Instalación | `Server=` |
   |---|---|
   | Mac con Docker | `localhost,1433` |
   | Windows con SQL Server Developer | `localhost` |
   | Windows con SQL Server Express | `localhost\\SQLEXPRESS` |

3. Ejecutar:

   ```bash
   cd Api/PedidosRestaurantes.Api
   dotnet watch
   ```

4. Abrir **http://localhost:5080/swagger**.

### Autenticación y permisos (JWT)

`POST /api/auth/login` valida las credenciales con `sp_Login` y devuelve un **token JWT** firmado con HS256 que vence en 60 minutos. El token lleva el `UsuarioId`, el correo, el **rol** y, según el rol, el `RestauranteId`, el `SedeId` o el `ClienteId`. En Swagger se pega en el botón **Authorize** (solo el token, sin la palabra `Bearer`).

| Endpoint | SP | Quién puede usarlo |
|---|---|---|
| `POST /api/auth/login` | `sp_Login` | Todos, sin token |
| `GET /api/sedes`, `GET /api/sedes/{id}` | `sp_ObtenerSedes`, `sp_ObtenerSedePorId` | Todos, sin token |
| `GET /api/sedes/{id}/menu` | `sp_ObtenerMenuPorSede` | Todos, sin token |
| `POST /api/auth/registro` | `sp_RegistrarUsuario` | AdminPlataforma; AdminRestaurante solo para su restaurante |
| `POST /api/restaurantes` | `sp_RegistrarRestaurante` | AdminPlataforma |
| `POST /api/pedidos` | `sp_CrearPedido` | Cliente, solo a su propio nombre |
| `PUT /api/pedidos/{id}/estado` | `sp_CambiarEstadoPedido` | EmpleadoSede (pedidos de su sede), AdminRestaurante (de su restaurante) |
| `POST /api/pedidos/{id}/cancelar` | `sp_CancelarPedido` | Cliente (sus pedidos), EmpleadoSede, AdminRestaurante |
| `POST /api/pedidos/{id}/pago` | `sp_RegistrarPago` | Cliente (sus pedidos), EmpleadoSede |

- Sin token, o con un token vencido o alterado: **401**.
- Con token, pero sin el rol o sin permiso sobre ese pedido: **403**.
- El `usuarioId` que queda en el historial y en los pagos sale del token, no del cuerpo de la petición.

### Acciones básicas de todas las tablas (CRUD)

Cada una de las 19 tablas tiene su controller en `Controllers/Crud/` con las 5 acciones básicas. Cada endpoint ejecuta el stored procedure correspondiente de `Queries PA/SP_<Tabla>.sql`:

| Acción | Verbo y ruta | SP |
|---|---|---|
| Leer todas | `GET /api/<tabla>` | `sp_Obtener<Tablas>` |
| Leer una | `GET /api/<tabla>/{id}` | `sp_Obtener<Tabla>PorId` |
| Agregar | `POST /api/<tabla>` | `sp_Insertar<Tabla>` |
| Actualizar | `PUT /api/<tabla>/{id}` | `sp_Actualizar<Tabla>` |
| Eliminar | `DELETE /api/<tabla>/{id}` | `sp_Eliminar<Tabla>` |

Tablas: `categoria`, `cliente`, `detallepedido`, `direccioncliente`, `entrega`, `estadopedido`, `historialestadopedido`, `metodopago`, `modalidad`, `pago`, `pedido`, `plansuscripcion`, `producto`, `productosede`, `restaurante`, `rol`, `sede`, `suscripcion` y `usuario`.

- La ruta va en singular para no chocar con los endpoints de negocio, que van en plural (`/api/pedidos`, `/api/sedes`).
- Las tablas con llave compuesta usan dos segmentos: `/api/productosede/{sedeId}/{productoId}` y `/api/detallepedido/{pedidoId}/{linea}`.
- `HistorialEstadoPedido` no tiene actualizar ni eliminar porque es una bitácora; en su lugar tiene `GET /api/historialestadopedido/pedido/{pedidoId}`.
- Extras: `POST /api/usuario/{id}/desbloquear` y `POST /api/auth/cambiar-contrasena` (cualquier usuario con sesión, para su propia contraseña).
- Los endpoints CRUD son de administración: solo **AdminPlataforma**.

Con esto, **los 104 stored procedures tienen un endpoint en Swagger** (95 CRUD + 11 de negocio).

### Usuarios de prueba

Los carga `Datos_Prueba.sql`. Todos tienen la contraseña `Prueba123!`.

| Correo | Rol |
|---|---|
| `admin@pedidosrestaurantes.cr` | AdminPlataforma |
| `admin@artesanos.cr` | AdminRestaurante (Artesanos) |
| `cocina.sanpedro@artesanos.cr` | EmpleadoSede (Artesanos, sede San Pedro) |
| `maria.rodriguez@correo.cr` | Cliente |

### Respuestas HTTP

| Situación | Código |
|---|---|
| Correcto | 200 |
| Datos inválidos o validación del SP | 400 |
| Sin sesión o credenciales incorrectas | 401 |
| Sin permiso | 403 |
| El registro no existe | 404 |
| Ya existe o el pedido está en un estado que no lo permite | 409 |
| Cuenta bloqueada | 423 |

---

## Códigos de error

Los procedimientos lanzan errores propios con `THROW`, y el API los traduce a un código HTTP. Cada parte del proyecto tiene su propio rango de números.

| Código | Mensaje |
|---|---|
| **Autenticación** | |
| 50001 | El correo ya está registrado. |
| 50002 | La contraseña debe tener al menos 8 caracteres. |
| 50003 | El rol no corresponde con el restaurante, sede o cliente indicado. |
| 50010 | Correo o contraseña incorrectos. |
| 50011 | La cuenta está bloqueada por demasiados intentos fallidos. |
| 50012 | La contraseña actual no es correcta. |
| **Pedidos y restaurantes** | |
| 51001 | El cliente no existe. |
| 51002 | La sede no existe o está inactiva. |
| 51003 | La modalidad no existe. |
| 51004 | Un pedido express necesita una dirección válida del cliente. |
| 51005 | La sede no ofrece servicio express. |
| 51006 | El pedido no tiene productos. |
| 51007 | Algún producto no está disponible en esta sede. |
| 51011 | Ya existe un restaurante con esa cédula jurídica. |
| 51012 | El plan no existe o no está activo. |
| **Estados del pedido** | |
| 52001 | El pedido no existe. |
| 52002 | El estado nuevo no existe. |
| 52003 | El pedido ya está en un estado final. |
| 52004 | Para cancelar un pedido use `ventas.sp_CancelarPedido`. |
| 52005 | Solo los pedidos express pueden pasar a En camino. |
| 52011 | El pedido no existe (cancelar). |
| 52012 | El pedido ya está entregado o cancelado. |
| **Pagos** | |
| 53001 | El pedido no existe. |
| 53002 | El pedido está cancelado. |
| 53003 | El monto no coincide con el total del pedido. |
| 53004 | El pedido ya tiene un pago aprobado. |
| 53005 | El método de pago no existe. |
| **CRUD** | |
| 54001 | `<Tabla>`: el registro no existe. |
| 54002 | `<Tabla>`: ya existe un registro con ese identificador. |
| **Triggers** | |
| 55001 | El historial de estados es solo de lectura: no se puede modificar ni eliminar. |
| 55002 | Un pedido en estado final (Entregado o Cancelado) no puede cambiar de estado. |

---

## Documentación adicional

| Archivo | Contenido |
|---|---|
| `Api/GUIA_API.md` | Cómo se construyó el API paso a paso, la tabla de permisos y los errores comunes |
| `Queries_Triggers_Funciones/Guia_Instalación.md` | Estados del pedido, triggers, funciones e instalación de R4 |
| `Queries PA/R4_Interpretacion_Planes.txt` | Análisis de los planes de ejecución |
| `GUIA_R3.md` | Reparto y especificación de la revisión 3 |
