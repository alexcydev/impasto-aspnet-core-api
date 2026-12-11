using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Impasto.Web.Excepciones;
using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public class ServicioProductos : IServicioProductos
{
    private readonly HttpClient _httpClient;

    public ServicioProductos(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ResultadoPaginado<ProductoViewModel>> ListarAsync(FiltroProductosViewModel filtro)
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

        if (filtro.IdCategoria.HasValue)
        {
            parametros.Add($"idCategoria={filtro.IdCategoria.Value}");
        }

        if (filtro.Estado.HasValue)
        {
            parametros.Add($"estado={filtro.Estado.Value.ToString().ToLowerInvariant()}");
        }

        var respuesta = await EnviarAsync(() => _httpClient.GetAsync("api/productos?" + string.Join("&", parametros)));
        ValidarRespuesta(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<ResultadoPaginado<ProductoViewModel>>()
            ?? new ResultadoPaginado<ProductoViewModel>();
    }

    public async Task<ProductoViewModel?> ObtenerAsync(int idProducto)
    {
        var respuesta = await EnviarAsync(() => _httpClient.GetAsync($"api/productos/{idProducto}"));

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<ProductoViewModel>();
    }

    public async Task<ResultadoOperacion> CrearAsync(ProductoFormViewModel modelo)
    {
        var respuesta = await EnviarAsync(() => _httpClient.PostAsJsonAsync("api/productos", ArmarCuerpo(modelo)));
        return await ConvertirAsync(respuesta);
    }

    public async Task<ResultadoOperacion> ActualizarAsync(ProductoFormViewModel modelo)
    {
        var respuesta = await EnviarAsync(() =>
            _httpClient.PutAsJsonAsync($"api/productos/{modelo.IdProducto}", ArmarCuerpo(modelo)));
        return await ConvertirAsync(respuesta);
    }

    public async Task<ResultadoOperacion> CambiarEstadoAsync(int idProducto, bool estado)
    {
        var contenido = JsonContent.Create(new { estado });
        var respuesta = await EnviarAsync(() => _httpClient.PatchAsync($"api/productos/{idProducto}/estado", contenido));
        return await ConvertirAsync(respuesta);
    }

    public async Task<List<CategoriaViewModel>> ListarCategoriasAsync()
    {
        var respuesta = await EnviarAsync(() => _httpClient.GetAsync("api/productos/categorias"));
        ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<List<CategoriaViewModel>>() ?? new();
    }

    public async Task<List<TamanioViewModel>> ListarTamaniosAsync()
    {
        var respuesta = await EnviarAsync(() => _httpClient.GetAsync("api/productos/tamanios"));
        ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<List<TamanioViewModel>>() ?? new();
    }

    private static object ArmarCuerpo(ProductoFormViewModel modelo)
    {
        return new
        {
            modelo.IdCategoria,
            modelo.IdTamanio,
            modelo.Nombre,
            modelo.Descripcion,
            modelo.Precio,
            modelo.Stock,
            modelo.Estado
        };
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

    private static async Task<ResultadoOperacion> ConvertirAsync(HttpResponseMessage respuesta)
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