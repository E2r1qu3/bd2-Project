namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.Entrega.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Entrega.sql.

public record InsertarEntregaRequest(
    int PedidoId,
    string ProveedorEntrega,
    string? CodigoSeguimiento,
    string Estado,
    DateTime? FechaSalida,
    DateTime? FechaEntrega);

public record ActualizarEntregaRequest(
    int PedidoId,
    string ProveedorEntrega,
    string Estado,
    string? CodigoSeguimiento,
    DateTime? FechaSalida,
    DateTime? FechaEntrega);
