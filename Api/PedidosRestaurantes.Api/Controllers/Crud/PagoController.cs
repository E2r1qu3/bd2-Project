using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.Pago: un endpoint por cada stored procedure de Queries PA/SP_Pago.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/pago")]
public class PagoController : CrudControllerBase
{
    public PagoController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerPagos
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerPagos", null);

    // ventas.sp_ObtenerPagoPorId
    [HttpGet("{pagoId}")]
    public Task<IActionResult> ObtenerPorId(int pagoId)
    {
        var p = new DynamicParameters();
        p.Add("PagoId", pagoId);
        return Uno("ventas.sp_ObtenerPagoPorId", p);
    }

    // ventas.sp_InsertarPago
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarPagoRequest request) =>
        Uno("ventas.sp_InsertarPago", new DynamicParameters(request));

    // ventas.sp_ActualizarPago
    [HttpPut("{pagoId}")]
    public Task<IActionResult> Actualizar(int pagoId, ActualizarPagoRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("PagoId", pagoId);
        return Uno("ventas.sp_ActualizarPago", p);
    }

    // ventas.sp_EliminarPago
    [HttpDelete("{pagoId}")]
    public Task<IActionResult> Eliminar(int pagoId)
    {
        var p = new DynamicParameters();
        p.Add("PagoId", pagoId);
        return Uno("ventas.sp_EliminarPago", p);
    }
}
