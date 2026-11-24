using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de core.Restaurante: un endpoint por cada stored procedure de Queries PA/SP_Restaurante.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/restaurante")]
public class RestauranteController : CrudControllerBase
{
    public RestauranteController(SqlExecutor db) : base(db) { }

    // core.sp_ObtenerRestaurantes
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("core.sp_ObtenerRestaurantes", null);

    // core.sp_ObtenerRestaurantePorId
    [HttpGet("{restauranteId}")]
    public Task<IActionResult> ObtenerPorId(int restauranteId)
    {
        var p = new DynamicParameters();
        p.Add("RestauranteId", restauranteId);
        return Uno("core.sp_ObtenerRestaurantePorId", p);
    }

    // core.sp_InsertarRestaurante
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarRestauranteRequest request) =>
        Uno("core.sp_InsertarRestaurante", new DynamicParameters(request));

    // core.sp_ActualizarRestaurante
    [HttpPut("{restauranteId}")]
    public Task<IActionResult> Actualizar(int restauranteId, ActualizarRestauranteRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("RestauranteId", restauranteId);
        return Uno("core.sp_ActualizarRestaurante", p);
    }

    // core.sp_EliminarRestaurante
    [HttpDelete("{restauranteId}")]
    public Task<IActionResult> Eliminar(int restauranteId)
    {
        var p = new DynamicParameters();
        p.Add("RestauranteId", restauranteId);
        return Uno("core.sp_EliminarRestaurante", p);
    }
}
