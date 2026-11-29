namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.HistorialEstadoPedido.
// Generado a partir de los parámetros de los SP en Queries PA/SP_HistorialEstadoPedido.sql.

public record InsertarHistorialEstadoPedidoRequest(
    int PedidoId,
    byte EstadoId,
    int? UsuarioId,
    string? Comentario);
