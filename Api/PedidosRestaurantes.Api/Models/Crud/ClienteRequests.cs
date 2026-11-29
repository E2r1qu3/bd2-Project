namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.Cliente.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Cliente.sql.

public record InsertarClienteRequest(
    string Nombre,
    string Apellidos,
    string Correo,
    string? Telefono);

public record ActualizarClienteRequest(
    string Nombre,
    string Apellidos,
    string Correo,
    string? Telefono);
