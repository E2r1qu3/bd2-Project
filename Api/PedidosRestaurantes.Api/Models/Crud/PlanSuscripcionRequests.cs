namespace PedidosRestaurantes.Api.Models.Crud;

// Cuerpos de las peticiones CRUD de core.PlanSuscripcion.
// Generado a partir de los parámetros de los SP en Queries PA/SP_PlanSuscripcion.sql.

public record InsertarPlanSuscripcionRequest(
    string Nombre,
    int MaxSedes,
    decimal PrecioMensual,
    bool Activo);

public record ActualizarPlanSuscripcionRequest(
    string Nombre,
    int MaxSedes,
    decimal PrecioMensual,
    bool Activo);
