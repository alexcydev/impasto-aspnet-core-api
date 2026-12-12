using System.Net;
using System.Net.Http.Json;
using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public class ServicioPromociones : IServicioPromociones
{
    private readonly HttpClient _httpClient;

    public ServicioPromociones(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ResultadoPaginado<PromocionViewModel>> ListarAsync(FiltroPromocionesViewModel filtro)
    {
        var parametros = new List<string>
        {
            $"pagina={filtro.Pagina}",
            $"tamanioPagina={filtro.TamanioPagina}"
        };

        if (!string.IsNullOrWhiteSpace(filtro.Nombre))
        {
            parametros.Add($"nombre={Uri.EscapeDataString(filtro.Nombre.Trim())}");
        }

        if (filtro.Estado.HasValue)
        {
            parametros.Add($"estado={filtro.Estado.Value.ToString().ToLowerInvariant()}");
        }

        var respuesta = await AyudanteApi.EnviarAsync(() =>
            _httpClient.GetAsync("api/promociones?" + string.Join("&", parametros)));
        AyudanteApi.ValidarRespuesta(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<ResultadoPaginado<PromocionViewModel>>()
            ?? new ResultadoPaginado<PromocionViewModel>();
    }

    public async Task<PromocionViewModel?> ObtenerAsync(int idPromocion)
    {
        var respuesta = await AyudanteApi.EnviarAsync(() => _httpClient.GetAsync($"api/promociones/{idPromocion}"));

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        AyudanteApi.ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<PromocionViewModel>();
    }

    public async Task<ResultadoOperacion> CambiarEstadoAsync(int idPromocion, bool estado)
    {
        var contenido = JsonContent.Create(new { estado });
        var respuesta = await AyudanteApi.EnviarAsync(() =>
            _httpClient.PatchAsync($"api/promociones/{idPromocion}/estado", contenido));
        return await AyudanteApi.ConvertirAsync(respuesta);
    }
}