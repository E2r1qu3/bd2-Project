using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.DetallePedido: un endpoint por cada stored procedure de Queries PA/SP_DetallePedido.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/detallepedido")]
public class DetallePedidoController : CrudControllerBase
{
    public DetallePedidoController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerDetallesPedido
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerDetallesPedido", null);

    // ventas.sp_ObtenerDetallePedidoPorId
    [HttpGet("{pedidoId}/{linea}")]
    public Task<IActionResult> ObtenerPorId(int pedidoId, short linea)
    {
        var p = new DynamicParameters();
        p.Add("PedidoId", pedidoId);
        p.Add("Linea", linea);
        return Uno("ventas.sp_ObtenerDetallePedidoPorId", p);
    }

    // ventas.sp_InsertarDetallePedido
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarDetallePedidoRequest request) =>
        Uno("ventas.sp_InsertarDetallePedido", new DynamicParameters(request));

    // ventas.sp_ActualizarDetallePedido
    [HttpPut("{pedidoId}/{linea}")]
    public Task<IActionResult> Actualizar(int pedidoId, short linea, ActualizarDetallePedidoRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("PedidoId", pedidoId);
        p.Add("Linea", linea);
        return Uno("ventas.sp_ActualizarDetallePedido", p);
    }

    // ventas.sp_EliminarDetallePedido
    [HttpDelete("{pedidoId}/{linea}")]
    public Task<IActionResult> Eliminar(int pedidoId, short linea)
    {
        var p = new DynamicParameters();
        p.Add("PedidoId", pedidoId);
        p.Add("Linea", linea);
        return Uno("ventas.sp_EliminarDetallePedido", p);
    }
}
