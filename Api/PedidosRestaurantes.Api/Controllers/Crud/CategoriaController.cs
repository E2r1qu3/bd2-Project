using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de menu.Categoria: un endpoint por cada stored procedure de Queries PA/SP_Categoria.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/categoria")]
public class CategoriaController : CrudControllerBase
{
    public CategoriaController(SqlExecutor db) : base(db) { }

    // menu.sp_ObtenerCategorias
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("menu.sp_ObtenerCategorias", null);

    // menu.sp_ObtenerCategoriaPorId
    [HttpGet("{categoriaId}")]
    public Task<IActionResult> ObtenerPorId(int categoriaId)
    {
        var p = new DynamicParameters();
        p.Add("CategoriaId", categoriaId);
        return Uno("menu.sp_ObtenerCategoriaPorId", p);
    }

    // menu.sp_InsertarCategoria
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarCategoriaRequest request) =>
        Uno("menu.sp_InsertarCategoria", new DynamicParameters(request));

    // menu.sp_ActualizarCategoria
    [HttpPut("{categoriaId}")]
    public Task<IActionResult> Actualizar(int categoriaId, ActualizarCategoriaRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("CategoriaId", categoriaId);
        return Uno("menu.sp_ActualizarCategoria", p);
    }

    // menu.sp_EliminarCategoria
    [HttpDelete("{categoriaId}")]
    public Task<IActionResult> Eliminar(int categoriaId)
    {
        var p = new DynamicParameters();
        p.Add("CategoriaId", categoriaId);
        return Uno("menu.sp_EliminarCategoria", p);
    }
}
