using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.Pedido: un endpoint por cada stored procedure de Queries PA/SP_Pedido.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/pedido")]
public class PedidoController : CrudControllerBase
{
    public PedidoController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerPedidos
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerPedidos", null);

    // ventas.sp_ObtenerPedidoPorId
    [HttpGet("{pedidoId}")]
    public Task<IActionResult> ObtenerPorId(int pedidoId)
    {
        var p = new DynamicParameters();
        p.Add("PedidoId", pedidoId);
        return Uno("ventas.sp_ObtenerPedidoPorId", p);
    }

    // ventas.sp_InsertarPedido
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarPedidoRequest request) =>
        Uno("ventas.sp_InsertarPedido", new DynamicParameters(request));

    // ventas.sp_ActualizarPedido
    [HttpPut("{pedidoId}")]
    public Task<IActionResult> Actualizar(int pedidoId, ActualizarPedidoRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("PedidoId", pedidoId);
        return Uno("ventas.sp_ActualizarPedido", p);
    }

    // ventas.sp_EliminarPedido
    [HttpDelete("{pedidoId}")]
    public Task<IActionResult> Eliminar(int pedidoId)
    {
        var p = new DynamicParameters();
        p.Add("PedidoId", pedidoId);
        return Uno("ventas.sp_EliminarPedido", p);
    }
}
