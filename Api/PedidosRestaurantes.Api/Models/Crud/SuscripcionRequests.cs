namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de core.Suscripcion.
// Generado a partir de los parámetros de los SP en Queries PA/SP_Suscripcion.sql.

public record InsertarSuscripcionRequest(
    int RestauranteId,
    int PlanId,
    DateTime FechaInicio,
    DateTime? FechaFin,
    string Estado);

public record ActualizarSuscripcionRequest(
    int RestauranteId,
    int PlanId,
    DateTime FechaInicio,
    string Estado,
    DateTime? FechaFin);
