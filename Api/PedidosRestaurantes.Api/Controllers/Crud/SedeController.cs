using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de core.Sede: un endpoint por cada stored procedure de Queries PA/SP_Sede.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/sede")]
public class SedeController : CrudControllerBase
{
    public SedeController(SqlExecutor db) : base(db) { }

    // core.sp_ObtenerSedes
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("core.sp_ObtenerSedes", null);

    // core.sp_ObtenerSedePorId
    [HttpGet("{sedeId}")]
    public Task<IActionResult> ObtenerPorId(int sedeId)
    {
        var p = new DynamicParameters();
        p.Add("SedeId", sedeId);
        return Uno("core.sp_ObtenerSedePorId", p);
    }

    // core.sp_InsertarSede
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarSedeRequest request) =>
        Uno("core.sp_InsertarSede", new DynamicParameters(request));

    // core.sp_ActualizarSede
    [HttpPut("{sedeId}")]
    public Task<IActionResult> Actualizar(int sedeId, ActualizarSedeRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("SedeId", sedeId);
        return Uno("core.sp_ActualizarSede", p);
    }

    // core.sp_EliminarSede
    [HttpDelete("{sedeId}")]
    public Task<IActionResult> Eliminar(int sedeId)
    {
        var p = new DynamicParameters();
        p.Add("SedeId", sedeId);
        return Uno("core.sp_EliminarSede", p);
    }
}
