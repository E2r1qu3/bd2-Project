using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.MetodoPago: un endpoint por cada stored procedure de Queries PA/SP_MetodoPago.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/metodopago")]
public class MetodoPagoController : CrudControllerBase
{
    public MetodoPagoController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerMetodosPago
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerMetodosPago", null);

    // ventas.sp_ObtenerMetodoPagoPorId
    [HttpGet("{metodoPagoId}")]
    public Task<IActionResult> ObtenerPorId(byte metodoPagoId)
    {
        var p = new DynamicParameters();
        p.Add("MetodoPagoId", metodoPagoId);
        return Uno("ventas.sp_ObtenerMetodoPagoPorId", p);
    }

    // ventas.sp_InsertarMetodoPago
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarMetodoPagoRequest request) =>
        Uno("ventas.sp_InsertarMetodoPago", new DynamicParameters(request));

    // ventas.sp_ActualizarMetodoPago
    [HttpPut("{metodoPagoId}")]
    public Task<IActionResult> Actualizar(byte metodoPagoId, ActualizarMetodoPagoRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("MetodoPagoId", metodoPagoId);
        return Uno("ventas.sp_ActualizarMetodoPago", p);
    }

    // ventas.sp_EliminarMetodoPago
    [HttpDelete("{metodoPagoId}")]
    public Task<IActionResult> Eliminar(byte metodoPagoId)
    {
        var p = new DynamicParameters();
        p.Add("MetodoPagoId", metodoPagoId);
        return Uno("ventas.sp_EliminarMetodoPago", p);
    }
}
