using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.DireccionCliente: un endpoint por cada stored procedure de Queries PA/SP_DireccionCliente.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/direccioncliente")]
public class DireccionClienteController : CrudControllerBase
{
    public DireccionClienteController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerDireccionesCliente
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerDireccionesCliente", null);

    // ventas.sp_ObtenerDireccionClientePorId
    [HttpGet("{direccionId}")]
    public Task<IActionResult> ObtenerPorId(int direccionId)
    {
        var p = new DynamicParameters();
        p.Add("DireccionId", direccionId);
        return Uno("ventas.sp_ObtenerDireccionClientePorId", p);
    }

    // ventas.sp_InsertarDireccionCliente
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarDireccionClienteRequest request) =>
        Uno("ventas.sp_InsertarDireccionCliente", new DynamicParameters(request));

    // ventas.sp_ActualizarDireccionCliente
    [HttpPut("{direccionId}")]
    public Task<IActionResult> Actualizar(int direccionId, ActualizarDireccionClienteRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("DireccionId", direccionId);
        return Uno("ventas.sp_ActualizarDireccionCliente", p);
    }

    // ventas.sp_EliminarDireccionCliente
    [HttpDelete("{direccionId}")]
    public Task<IActionResult> Eliminar(int direccionId)
    {
        var p = new DynamicParameters();
        p.Add("DireccionId", direccionId);
        return Uno("ventas.sp_EliminarDireccionCliente", p);
    }
}
