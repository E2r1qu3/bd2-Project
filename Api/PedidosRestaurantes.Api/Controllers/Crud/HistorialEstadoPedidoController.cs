using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.HistorialEstadoPedido: un endpoint por cada stored procedure de Queries PA/SP_HistorialEstadoPedido.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/historialestadopedido")]
public class HistorialEstadoPedidoController : CrudControllerBase
{
    public HistorialEstadoPedidoController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerHistorialEstadoPedido
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerHistorialEstadoPedido", null);

    // ventas.sp_ObtenerHistorialEstadoPedidoPorId
    [HttpGet("{historialId}")]
    public Task<IActionResult> ObtenerPorId(long historialId)
    {
        var p = new DynamicParameters();
        p.Add("HistorialId", historialId);
        return Uno("ventas.sp_ObtenerHistorialEstadoPedidoPorId", p);
    }

    // ventas.sp_InsertarHistorialEstadoPedido
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarHistorialEstadoPedidoRequest request) =>
        Uno("ventas.sp_InsertarHistorialEstadoPedido", new DynamicParameters(request));

    // ventas.sp_ObtenerHistorialPorPedido
    [HttpGet("pedido/{pedidoId}")]
    public Task<IActionResult> ObtenerPorPedido(int pedidoId) =>
        Listar("ventas.sp_ObtenerHistorialPorPedido", new { PedidoId = pedidoId });
}
