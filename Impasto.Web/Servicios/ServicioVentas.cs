using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Impasto.Web.Excepciones;
using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public class ServicioVentas : IServicioVentas
{
    private readonly HttpClient _httpClient;

    public ServicioVentas(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ProductoVentaViewModel>> ListarProductosAsync()
    {
        var respuesta = await EnviarAsync(() => _httpClient.GetAsync("api/ventas/productos"));
        ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<List<ProductoVentaViewModel>>() ?? new();
    }

    public async Task<ClienteVentaViewModel?> BuscarClienteAsync(string dni)
    {
        var respuesta = await EnviarAsync(() => _httpClient.GetAsync($"api/ventas/clientes/{Uri.EscapeDataString(dni)}"));

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<ClienteVentaViewModel>();
    }

    public async Task<(ResultadoVentaViewModel? Resultado, string? Error)> RegistrarAsync(RegistrarVentaRequest solicitud)
    {
        var respuesta = await EnviarAsync(() => _httpClient.PostAsJsonAsync("api/ventas", solicitud));

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new SesionExpiradaException();
        }

        if (respuesta.IsSuccessStatusCode)
        {
            var resultado = await respuesta.Content.ReadFromJsonAsync<ResultadoVentaViewModel>();
            return (resultado, null);
        }

        return (null, await LeerMensajeAsync(respuesta));
    }

    public async Task<BoletaViewModel?> ObtenerBoletaAsync(int idVenta)
    {
        var respuesta = await EnviarAsync(() => _httpClient.GetAsync($"api/ventas/{idVenta}/boleta"));

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<BoletaViewModel>();
    }

    private static async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> envio)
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

    private static void ValidarRespuesta(HttpResponseMessage respuesta)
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

        return "La venta no pudo registrarse.";
    }
}
