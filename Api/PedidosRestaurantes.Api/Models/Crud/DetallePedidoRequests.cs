namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.DetallePedido.
// Generado a partir de los parámetros de los SP en Queries PA/SP_DetallePedido.sql.

public record InsertarDetallePedidoRequest(
    int PedidoId,
    short Linea,
    int ProductoId,
    short Cantidad,
    decimal PrecioUnitario,
    string? Nota);

public record ActualizarDetallePedidoRequest(
    int ProductoId,
    short Cantidad,
    decimal PrecioUnitario,
    string? Nota);
