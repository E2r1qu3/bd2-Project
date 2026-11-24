namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de core.Sede.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Sede.sql.

public record InsertarSedeRequest(
    int RestauranteId,
    string Nombre,
    string Provincia,
    string Canton,
    string DireccionExacta,
    TimeSpan HoraApertura,
    TimeSpan HoraCierre,
    string? Telefono,
    bool OfreceExpress,
    bool Activa);

public record ActualizarSedeRequest(
    int RestauranteId,
    string Nombre,
    string Provincia,
    string Canton,
    string DireccionExacta,
    TimeSpan HoraApertura,
    TimeSpan HoraCierre,
    bool OfreceExpress,
    bool Activa,
    string? Telefono);
