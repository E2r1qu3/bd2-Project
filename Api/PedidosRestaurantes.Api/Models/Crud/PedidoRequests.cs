namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.Pedido.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Pedido.sql.

public record InsertarPedidoRequest(
    int ClienteId,
    int SedeId,
    byte ModalidadId,
    byte EstadoId,
    int? DireccionId,
    decimal Subtotal,
    decimal Impuesto,
    decimal CostoEnvio,
    string? Notas);

public record ActualizarPedidoRequest(
    int ClienteId,
    int SedeId,
    byte ModalidadId,
    decimal Subtotal,
    decimal Impuesto,
    decimal CostoEnvio,
    int? DireccionId,
    string? Notas);
