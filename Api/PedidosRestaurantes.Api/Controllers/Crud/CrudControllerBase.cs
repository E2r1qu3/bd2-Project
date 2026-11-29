using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PedidosRestaurantes.Api.Data;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// Base de los controllers CRUD: ejecuta el SP y traduce sus errores a respuestas HTTP.
// Los resultados se devuelven tal como los entrega el SP (Dapper los convierte a JSON).
public abstract class CrudControllerBase : ControllerBase
{
    private readonly SqlExecutor _db;

    protected CrudControllerBase(SqlExecutor db)
    {
        _db = db;
    }

    // Para los SP que devuelven varias filas (Obtener...).
    protected async Task<IActionResult> Listar(string sp, object? parametros)
    {
        try
        {
            return Ok(await _db.QueryAsync<dynamic>(sp, parametros));
        }
        catch (SqlException ex)
        {
            return Error(ex);
        }
    }

    // Para los SP que devuelven una sola fila: ObtenerPorId, Insertar (Id),
    // Actualizar y Eliminar (FilasAfectadas).
    protected async Task<IActionResult> Uno(string sp, object? parametros)
    {
        try
        {
            object? fila = await _db.QuerySingleOrDefaultAsync<dynamic>(sp, parametros);
            return fila is null ? NotFound(new { mensaje = "No existe un registro con ese identificador." }) : Ok(fila);
        }
        catch (SqlException ex)
        {
            return Error(ex);
        }
    }

    // Errores de los SP (THROW) y de las restricciones de la base, traducidos a HTTP.
    private IActionResult Error(SqlException ex)
    {
        var cuerpo = new { error = ex.Number, mensaje = ex.Message };
        return ex.Number switch
        {
            54001 => NotFound(cuerpo),                   // el registro no existe
            54002 or 50001 => Conflict(cuerpo),          // el identificador o el correo ya existe
            2627 or 2601 => Conflict(cuerpo),            // valor duplicado (UNIQUE)
            547 => Conflict(cuerpo),                     // llave foránea o regla CHECK
            515 => BadRequest(cuerpo),                   // falta un dato obligatorio
            >= 50000 and < 60000 => BadRequest(cuerpo),  // validaciones propias de los SP
            _ => throw ex
        };
    }
}
