using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de menu.ProductoSede: un endpoint por cada stored procedure de Queries PA/SP_ProductoSede.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/productosede")]
public class ProductoSedeController : CrudControllerBase
{
    public ProductoSedeController(SqlExecutor db) : base(db) { }

    // menu.sp_ObtenerProductosSede
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("menu.sp_ObtenerProductosSede", null);

    // menu.sp_ObtenerProductoSedePorId
    [HttpGet("{sedeId}/{productoId}")]
    public Task<IActionResult> ObtenerPorId(int sedeId, int productoId)
    {
        var p = new DynamicParameters();
        p.Add("SedeId", sedeId);
        p.Add("ProductoId", productoId);
        return Uno("menu.sp_ObtenerProductoSedePorId", p);
    }

    // menu.sp_InsertarProductoSede
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarProductoSedeRequest request) =>
        Uno("menu.sp_InsertarProductoSede", new DynamicParameters(request));

    // menu.sp_ActualizarProductoSede
    [HttpPut("{sedeId}/{productoId}")]
    public Task<IActionResult> Actualizar(int sedeId, int productoId, ActualizarProductoSedeRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("SedeId", sedeId);
        p.Add("ProductoId", productoId);
        return Uno("menu.sp_ActualizarProductoSede", p);
    }

    // menu.sp_EliminarProductoSede
    [HttpDelete("{sedeId}/{productoId}")]
    public Task<IActionResult> Eliminar(int sedeId, int productoId)
    {
        var p = new DynamicParameters();
        p.Add("SedeId", sedeId);
        p.Add("ProductoId", productoId);
        return Uno("menu.sp_EliminarProductoSede", p);
    }
}
