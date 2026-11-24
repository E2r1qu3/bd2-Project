namespace PedidosRestaurantes.Api.Models;

// Cuerpo de POST /api/auth/cambiar-contrasena (el UsuarioId sale del token).
public record CambiarContrasenaRequest(string ContrasenaActual, string ContrasenaNueva);
