using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.Entrega: un endpoint por cada stored procedure de Queries PA/SP_Entrega.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/entrega")]
public class EntregaController : CrudControllerBase
{
    public EntregaController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerEntregas
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerEntregas", null);

    // ventas.sp_ObtenerEntregaPorId
    [HttpGet("{entregaId}")]
    public Task<IActionResult> ObtenerPorId(int entregaId)
    {
        var p = new DynamicParameters();
        p.Add("EntregaId", entregaId);
        return Uno("ventas.sp_ObtenerEntregaPorId", p);
    }

    // ventas.sp_InsertarEntrega
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarEntregaRequest request) =>
        Uno("ventas.sp_InsertarEntrega", new DynamicParameters(request));

    // ventas.sp_ActualizarEntrega
    [HttpPut("{entregaId}")]
    public Task<IActionResult> Actualizar(int entregaId, ActualizarEntregaRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("EntregaId", entregaId);
        return Uno("ventas.sp_ActualizarEntrega", p);
    }

    // ventas.sp_EliminarEntrega
    [HttpDelete("{entregaId}")]
    public Task<IActionResult> Eliminar(int entregaId)
    {
        var p = new DynamicParameters();
        p.Add("EntregaId", entregaId);
        return Uno("ventas.sp_EliminarEntrega", p);
    }
}
