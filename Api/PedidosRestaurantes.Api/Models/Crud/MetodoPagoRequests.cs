namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.MetodoPago.
// Generado a partir de los parámetros de los SP en Queries PA/SP_MetodoPago.sql.

public record InsertarMetodoPagoRequest(
    byte MetodoPagoId,
    string Nombre);

public record ActualizarMetodoPagoRequest(
    string Nombre);
