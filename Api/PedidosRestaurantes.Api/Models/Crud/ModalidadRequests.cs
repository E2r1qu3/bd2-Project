namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de ventas.Modalidad.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Modalidad.sql.

public record InsertarModalidadRequest(
    byte ModalidadId,
    string Nombre,
    bool RequiereDireccion);

public record ActualizarModalidadRequest(
    string Nombre,
    bool RequiereDireccion);
