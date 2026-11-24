using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de seguridad.Usuario: un endpoint por cada stored procedure de Queries PA/SP_Usuario.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/usuario")]
public class UsuarioController : CrudControllerBase
{
    public UsuarioController(SqlExecutor db) : base(db) { }

    // seguridad.sp_ObtenerUsuarios
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("seguridad.sp_ObtenerUsuarios", null);

    // seguridad.sp_ObtenerUsuarioPorId
    [HttpGet("{usuarioId}")]
    public Task<IActionResult> ObtenerPorId(int usuarioId)
    {
        var p = new DynamicParameters();
        p.Add("UsuarioId", usuarioId);
        return Uno("seguridad.sp_ObtenerUsuarioPorId", p);
    }

    // seguridad.sp_InsertarUsuario
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarUsuarioRequest request) =>
        Uno("seguridad.sp_InsertarUsuario", new DynamicParameters(request));

    // seguridad.sp_ActualizarUsuario
    [HttpPut("{usuarioId}")]
    public Task<IActionResult> Actualizar(int usuarioId, ActualizarUsuarioRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("UsuarioId", usuarioId);
        return Uno("seguridad.sp_ActualizarUsuario", p);
    }

    // seguridad.sp_EliminarUsuario
    [HttpDelete("{usuarioId}")]
    public Task<IActionResult> Eliminar(int usuarioId)
    {
        var p = new DynamicParameters();
        p.Add("UsuarioId", usuarioId);
        return Uno("seguridad.sp_EliminarUsuario", p);
    }

    // seguridad.sp_DesbloquearUsuario
    [HttpPost("{usuarioId}/desbloquear")]
    public Task<IActionResult> Desbloquear(int usuarioId) =>
        Uno("seguridad.sp_DesbloquearUsuario", new { UsuarioId = usuarioId });
}
