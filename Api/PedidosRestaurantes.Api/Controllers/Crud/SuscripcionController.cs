using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de core.Suscripcion: un endpoint por cada stored procedure de Queries PA/SP_Suscripcion.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/suscripcion")]
public class SuscripcionController : CrudControllerBase
{
    public SuscripcionController(SqlExecutor db) : base(db) { }

    // core.sp_ObtenerSuscripciones
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("core.sp_ObtenerSuscripciones", null);

    // core.sp_ObtenerSuscripcionPorId
    [HttpGet("{suscripcionId}")]
    public Task<IActionResult> ObtenerPorId(int suscripcionId)
    {
        var p = new DynamicParameters();
        p.Add("SuscripcionId", suscripcionId);
        return Uno("core.sp_ObtenerSuscripcionPorId", p);
    }

    // core.sp_InsertarSuscripcion
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarSuscripcionRequest request) =>
        Uno("core.sp_InsertarSuscripcion", new DynamicParameters(request));

    // core.sp_ActualizarSuscripcion
    [HttpPut("{suscripcionId}")]
    public Task<IActionResult> Actualizar(int suscripcionId, ActualizarSuscripcionRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("SuscripcionId", suscripcionId);
        return Uno("core.sp_ActualizarSuscripcion", p);
    }

    // core.sp_EliminarSuscripcion
    [HttpDelete("{suscripcionId}")]
    public Task<IActionResult> Eliminar(int suscripcionId)
    {
        var p = new DynamicParameters();
        p.Add("SuscripcionId", suscripcionId);
        return Uno("core.sp_EliminarSuscripcion", p);
    }
}
