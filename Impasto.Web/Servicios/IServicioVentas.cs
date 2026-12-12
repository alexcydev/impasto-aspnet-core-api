using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public interface IServicioVentas
{
    Task<List<ProductoVentaViewModel>> ListarProductosAsync();
    Task<ClienteVentaViewModel?> BuscarClienteAsync(string dni);
    Task<(ResultadoVentaViewModel? Resultado, string? Error)> RegistrarAsync(RegistrarVentaRequest solicitud);
    Task<BoletaViewModel?> ObtenerBoletaAsync(int idVenta);
}
