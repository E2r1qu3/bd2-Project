using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.Cliente: un endpoint por cada stored procedure de Queries PA/SP_Cliente.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/cliente")]
public class ClienteController : CrudControllerBase
{
    public ClienteController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerClientes
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerClientes", null);

    // ventas.sp_ObtenerClientePorId
    [HttpGet("{clienteId}")]
    public Task<IActionResult> ObtenerPorId(int clienteId)
    {
        var p = new DynamicParameters();
        p.Add("ClienteId", clienteId);
        return Uno("ventas.sp_ObtenerClientePorId", p);
    }

    // ventas.sp_InsertarCliente
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarClienteRequest request) =>
        Uno("ventas.sp_InsertarCliente", new DynamicParameters(request));

    // ventas.sp_ActualizarCliente
    [HttpPut("{clienteId}")]
    public Task<IActionResult> Actualizar(int clienteId, ActualizarClienteRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("ClienteId", clienteId);
        return Uno("ventas.sp_ActualizarCliente", p);
    }

    // ventas.sp_EliminarCliente
    [HttpDelete("{clienteId}")]
    public Task<IActionResult> Eliminar(int clienteId)
    {
        var p = new DynamicParameters();
        p.Add("ClienteId", clienteId);
        return Uno("ventas.sp_EliminarCliente", p);
    }
}
