namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de core.Restaurante.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Restaurante.sql.

public record InsertarRestauranteRequest(
    string Nombre,
    string CedulaJuridica,
    string Correo,
    string? Telefono,
    bool Activo);

public record ActualizarRestauranteRequest(
    string Nombre,
    string CedulaJuridica,
    string Correo,
    bool Activo,
    string? Telefono);
