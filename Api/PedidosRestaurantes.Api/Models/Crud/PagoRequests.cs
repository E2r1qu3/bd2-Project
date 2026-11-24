namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.Pago.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Pago.sql.

public record InsertarPagoRequest(
    int PedidoId,
    byte MetodoPagoId,
    decimal Monto,
    string Estado,
    string? ReferenciaExterna);

public record ActualizarPagoRequest(
    int PedidoId,
    byte MetodoPagoId,
    decimal Monto,
    string Estado,
    string? ReferenciaExterna);
