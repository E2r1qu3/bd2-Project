namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de seguridad.Usuario.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Usuario.sql.

public record InsertarUsuarioRequest(
    string Correo,
    string Contrasena,
    byte RolId,
    int? RestauranteId,
    int? SedeId,
    int? ClienteId);

public record ActualizarUsuarioRequest(
    string Correo,
    byte RolId,
    int? RestauranteId,
    int? SedeId,
    int? ClienteId,
    bool Activo);
