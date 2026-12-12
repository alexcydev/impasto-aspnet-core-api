using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Impasto.Web.Excepciones;
using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public static class AyudanteApi
{
    public static async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> envio)
    {
        try
        {
            return await envio();
        }
        catch (HttpRequestException)
        {
            throw new ApiException("No se pudo conectar con el servidor.");
        }
    }

    public static void ValidarRespuesta(HttpResponseMessage respuesta)
    {
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new SesionExpiradaException();
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new ApiException("El servidor no pudo completar la solicitud.");
        }
    }

    public static async Task<ResultadoOperacion> ConvertirAsync(HttpResponseMessage respuesta)
    {
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new SesionExpiradaException();
        }

        if (respuesta.IsSuccessStatusCode)
        {
            return new ResultadoOperacion { Exito = true };
        }

        return new ResultadoOperacion { Exito = false, Mensaje = await LeerMensajeAsync(respuesta) };
    }

    private static async Task<string> LeerMensajeAsync(HttpResponseMessage respuesta)
    {
        try
        {
            var error = await respuesta.Content.ReadFromJsonAsync<ErrorApi>();

            if (!string.IsNullOrWhiteSpace(error?.Mensaje))
            {
                return error.Mensaje;
            }
        }
        catch (JsonException)
        {
        }

        return "La operación no pudo completarse.";
    }
}