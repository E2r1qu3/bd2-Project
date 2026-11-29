namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de seguridad.Rol.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Rol.sql.

public record InsertarRolRequest(
    byte RolId,
    string Nombre,
    string? Descripcion);

public record ActualizarRolRequest(
    string Nombre,
    string? Descripcion);
