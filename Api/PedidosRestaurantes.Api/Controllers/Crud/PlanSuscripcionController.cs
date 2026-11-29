using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de core.PlanSuscripcion: un endpoint por cada stored procedure de Queries PA/SP_PlanSuscripcion.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/plansuscripcion")]
public class PlanSuscripcionController : CrudControllerBase
{
    public PlanSuscripcionController(SqlExecutor db) : base(db) { }

    // core.sp_ObtenerPlanesSuscripcion
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("core.sp_ObtenerPlanesSuscripcion", null);

    // core.sp_ObtenerPlanSuscripcionPorId
    [HttpGet("{planId}")]
    public Task<IActionResult> ObtenerPorId(int planId)
    {
        var p = new DynamicParameters();
        p.Add("PlanId", planId);
        return Uno("core.sp_ObtenerPlanSuscripcionPorId", p);
    }

    // core.sp_InsertarPlanSuscripcion
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarPlanSuscripcionRequest request) =>
        Uno("core.sp_InsertarPlanSuscripcion", new DynamicParameters(request));

    // core.sp_ActualizarPlanSuscripcion
    [HttpPut("{planId}")]
    public Task<IActionResult> Actualizar(int planId, ActualizarPlanSuscripcionRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("PlanId", planId);
        return Uno("core.sp_ActualizarPlanSuscripcion", p);
    }

    // core.sp_EliminarPlanSuscripcion
    [HttpDelete("{planId}")]
    public Task<IActionResult> Eliminar(int planId)
    {
        var p = new DynamicParameters();
        p.Add("PlanId", planId);
        return Uno("core.sp_EliminarPlanSuscripcion", p);
    }
}
