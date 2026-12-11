using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public interface IServicioAutenticacion
{
    Task<(RespuestaLoginApi? Respuesta, string? Error)> IniciarSesionAsync(LoginViewModel modelo);
}