using System.Net;
using System.Net.Http.Json;
using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public class ServicioAutenticacion : IServicioAutenticacion
{
    private readonly HttpClient _httpClient;

    public ServicioAutenticacion(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<(RespuestaLoginApi? Respuesta, string? Error)> IniciarSesionAsync(LoginViewModel modelo)
    {
        try
        {
            var respuesta = await _httpClient.PostAsJsonAsync("api/auth/login",
                new { modelo.NombreUsuario, modelo.Clave });

            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (null, "Usuario o clave incorrectos.");
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                return (null, "No se pudo iniciar sesión. Intente nuevamente.");
            }

            var datos = await respuesta.Content.ReadFromJsonAsync<RespuestaLoginApi>();

            return datos is null
                ? (null, "La respuesta del servidor no es válida.")
                : (datos, null);
        }
        catch (HttpRequestException)
        {
            return (null, "No se pudo conectar con el servidor.");
        }
    }
}