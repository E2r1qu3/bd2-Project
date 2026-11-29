namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de menu.ProductoSede.
// Generado a partir de los parámetros de los SP en Queries PA/SP_ProductoSede.sql.

public record InsertarProductoSedeRequest(
    int SedeId,
    int ProductoId,
    bool Disponible,
    decimal? PrecioSede);

public record ActualizarProductoSedeRequest(
    bool Disponible,
    decimal? PrecioSede);
