using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosRestaurantes.Api.Data;
using PedidosRestaurantes.Api.Models.Crud;
using PedidosRestaurantes.Api.Services;

namespace PedidosRestaurantes.Api.Controllers.Crud;

// CRUD de ventas.Modalidad: un endpoint por cada stored procedure de Queries PA/SP_Modalidad.sql.
// Son herramientas de administración: solo AdminPlataforma.
[Authorize(Roles = Roles.AdminPlataforma)]
[ApiController]
[Route("api/modalidad")]
public class ModalidadController : CrudControllerBase
{
    public ModalidadController(SqlExecutor db) : base(db) { }

    // ventas.sp_ObtenerModalidades
    [HttpGet]
    public Task<IActionResult> Obtener() => Listar("ventas.sp_ObtenerModalidades", null);

    // ventas.sp_ObtenerModalidadPorId
    [HttpGet("{modalidadId}")]
    public Task<IActionResult> ObtenerPorId(byte modalidadId)
    {
        var p = new DynamicParameters();
        p.Add("ModalidadId", modalidadId);
        return Uno("ventas.sp_ObtenerModalidadPorId", p);
    }

    // ventas.sp_InsertarModalidad
    [HttpPost]
    public Task<IActionResult> Insertar(InsertarModalidadRequest request) =>
        Uno("ventas.sp_InsertarModalidad", new DynamicParameters(request));

    // ventas.sp_ActualizarModalidad
    [HttpPut("{modalidadId}")]
    public Task<IActionResult> Actualizar(byte modalidadId, ActualizarModalidadRequest request)
    {
        var p = new DynamicParameters(request);
        p.Add("ModalidadId", modalidadId);
        return Uno("ventas.sp_ActualizarModalidad", p);
    }

    // ventas.sp_EliminarModalidad
    [HttpDelete("{modalidadId}")]
    public Task<IActionResult> Eliminar(byte modalidadId)
    {
        var p = new DynamicParameters();
        p.Add("ModalidadId", modalidadId);
        return Uno("ventas.sp_EliminarModalidad", p);
    }
}
