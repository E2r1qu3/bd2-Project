namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de menu.Producto.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Producto.sql.

public record InsertarProductoRequest(
    int RestauranteId,
    int CategoriaId,
    string Nombre,
    decimal PrecioBase,
    string? Descripcion,
    string? ImagenUrl,
    bool Activo);

public record ActualizarProductoRequest(
    int RestauranteId,
    int CategoriaId,
    string Nombre,
    decimal PrecioBase,
    bool Activo,
    string? Descripcion,
    string? ImagenUrl);
