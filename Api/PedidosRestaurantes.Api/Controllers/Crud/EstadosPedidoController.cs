using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.EstadoPedido: un endpoint por cada stored procedure de Queries PA/SP_EstadoPedido.sql.
// Son herramientas de administración: solo AdminPlataforma.
// Se llama EstadosPedido (en plural) para no mezclarse en Swagger con EstadoPedidoController,
// que es el de cambiar estado y cancelar pedidos.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/estadopedido")]
public class EstadosPedidoController : CrudControllerBase
{
    public EstadosPedidoController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerEstadosPedido
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerEstadosPedido", null);

    // ventas.sp_ObtenerEstadoPedidoPorId
    [HttpGet("{estadoId}")]
    public Task<IActionResult> ObtenerPorId(byte estadoId)
    {
        var p = new DynamicParameters();
        p.Add("EstadoId", estadoId);
        return Uno("ventas.sp_ObtenerEstadoPedidoPorId", p);
    }

    // ventas.sp_InsertarEstadoPedido
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarEstadoPedidoRequest request) =>
        Uno("ventas.sp_InsertarEstadoPedido", new DynamicParameters(request));

    // ventas.sp_ActualizarEstadoPedido
    [HttpPut("{estadoId}")]
    public Task<IActionResult> Actualizar(byte estadoId, ActualizarEstadoPedidoRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("EstadoId", estadoId);
        return Uno("ventas.sp_ActualizarEstadoPedido", p);
    }

    // ventas.sp_EliminarEstadoPedido
    [HttpDelete("{estadoId}")]
    public Task<IActionResult> Eliminar(byte estadoId)
    {
        var p = new DynamicParameters();
        p.Add("EstadoId", estadoId);
        return Uno("ventas.sp_EliminarEstadoPedido", p);
    }
}
