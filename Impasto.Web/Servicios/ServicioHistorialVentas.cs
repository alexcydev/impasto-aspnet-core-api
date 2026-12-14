
using System.Net;
using System.Net.Http.Json;
using System.Globalization;
using Impasto.Web.Models;

namespace Impasto.Web.Servicios
{
    public class ServicioHistorialVentas
        : IServicioHistorialVentas
    {
        private readonly HttpClient _http;

        public ServicioHistorialVentas(HttpClient http)
        {
            _http = http;
        }

        public async Task<ResultadoPaginado<HistorialVenta>>
            ListarAsync(FiltroVentasViewModel filtro)
        {
            var parametros = new List<string>
            {
                $"pagina={filtro.Pagina}",
                $"tamanioPagina={filtro.TamanioPagina}"
            };

            if (filtro.Desde.HasValue)
            {
                parametros.Add("desde=" +
                    filtro.Desde.Value.ToString(
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture));
            }

            if (filtro.Hasta.HasValue)
            {
                parametros.Add("hasta=" +
                    filtro.Hasta.Value.ToString(
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture));
            }

            if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            {
                parametros.Add("busqueda=" +
                    Uri.EscapeDataString(
                        filtro.Busqueda.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(filtro.MetodoPago))
            {
                parametros.Add("metodoPago=" +
                    Uri.EscapeDataString(
                        filtro.MetodoPago));
            }

            var url = "api/historialventas?" +
                string.Join("&", parametros);

            using var respuesta =
                await AyudanteApi.EnviarAsync(
                    () => _http.GetAsync(url));

            AyudanteApi.ValidarRespuesta(respuesta);

            return await respuesta.Content
                .ReadFromJsonAsync<
                    ResultadoPaginado<HistorialVenta>>()
                ?? new ResultadoPaginado<HistorialVenta>();
        }

        public async Task<HistorialVenta?> ObtenerAsync(int id)
        {
            using var respuesta =
                await AyudanteApi.EnviarAsync(
                    () => _http.GetAsync(
                        $"api/historialventas/{id}"));

            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            AyudanteApi.ValidarRespuesta(respuesta);

            return await respuesta.Content
                .ReadFromJsonAsync<HistorialVenta>();
        }
    }
}
