using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de seguridad.Rol: un endpoint por cada stored procedure de Queries PA/SP_Rol.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/rol")]
public class RolController : CrudControllerBase
{
    public RolController(SqlExecutor db) : base(db) { }

    // seguridad.sp_ObtenerRoles
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("seguridad.sp_ObtenerRoles", null);

    // seguridad.sp_ObtenerRolPorId
    [HttpGet("{rolId}")]
    public Task<IActionResult> ObtenerPorId(byte rolId)
    {
        var p = new DynamicParameters();
        p.Add("RolId", rolId);
        return Uno("seguridad.sp_ObtenerRolPorId", p);
    }

    // seguridad.sp_InsertarRol
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarRolRequest request) =>
        Uno("seguridad.sp_InsertarRol", new DynamicParameters(request));

    // seguridad.sp_ActualizarRol
    [HttpPut("{rolId}")]
    public Task<IActionResult> Actualizar(byte rolId, ActualizarRolRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("RolId", rolId);
        return Uno("seguridad.sp_ActualizarRol", p);
    }

    // seguridad.sp_EliminarRol
    [HttpDelete("{rolId}")]
    public Task<IActionResult> Eliminar(byte rolId)
    {
        var p = new DynamicParameters();
        p.Add("RolId", rolId);
        return Uno("seguridad.sp_EliminarRol", p);
    }
}
