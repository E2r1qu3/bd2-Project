namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.DireccionCliente.
// Generado a partir de los parámetros de los SP en Queries PA/SP_DireccionCliente.sql.

public record InsertarDireccionClienteRequest(
    int ClienteId,
    string Alias,
    string Provincia,
    string Canton,
    string Distrito,
    string Detalle,
    decimal? Latitud,
    decimal? Longitud,
    bool Activa);

public record ActualizarDireccionClienteRequest(
    int ClienteId,
    string Alias,
    string Provincia,
    string Canton,
    string Distrito,
    string Detalle,
    bool Activa,
    decimal? Latitud,
    decimal? Longitud);
