using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de menu.Producto: un endpoint por cada stored procedure de Queries PA/SP_Producto.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/producto")]
public class ProductoController : CrudControllerBase
{
    public ProductoController(SqlExecutor db) : base(db) { }

    // menu.sp_ObtenerProductos
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("menu.sp_ObtenerProductos", null);

    // menu.sp_ObtenerProductoPorId
    [HttpGet("{productoId}")]
    public Task<IActionResult> ObtenerPorId(int productoId)
    {
        var p = new DynamicParameters();
        p.Add("ProductoId", productoId);
        return Uno("menu.sp_ObtenerProductoPorId", p);
    }

    // menu.sp_InsertarProducto
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarProductoRequest request) =>
        Uno("menu.sp_InsertarProducto", new DynamicParameters(request));

    // menu.sp_ActualizarProducto
    [HttpPut("{productoId}")]
    public Task<IActionResult> Actualizar(int productoId, ActualizarProductoRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("ProductoId", productoId);
        return Uno("menu.sp_ActualizarProducto", p);
    }

    // menu.sp_EliminarProducto
    [HttpDelete("{productoId}")]
    public Task<IActionResult> Eliminar(int productoId)
    {
        var p = new DynamicParameters();
        p.Add("ProductoId", productoId);
        return Uno("menu.sp_EliminarProducto", p);
    }
}
