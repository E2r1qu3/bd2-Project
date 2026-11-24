namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.EstadoPedido.
// Generado a partir de los parámetros de los SP en Queries PA/SP_EstadoPedido.sql.

public record InsertarEstadoPedidoRequest(
    byte EstadoId,
    string Nombre,
    bool EsFinal);

public record ActualizarEstadoPedidoRequest(
    string Nombre,
    bool EsFinal);
