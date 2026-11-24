namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de menu.Categoria.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Categoria.sql.

public record InsertarCategoriaRequest(
    int RestauranteId,
    string Nombre,
    short Orden);

public record ActualizarCategoriaRequest(
    int RestauranteId,
    string Nombre,
    short Orden);
