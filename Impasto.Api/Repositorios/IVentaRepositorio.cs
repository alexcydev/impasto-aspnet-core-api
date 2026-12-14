using Impasto.Api.Dtos;

namespace Impasto.Api.Repositorios;

public interface IVentaRepositorio
{
    Task<List<ProductoVentaDto>> ListarProductosAsync();
    Task<ClienteDto?> BuscarClienteAsync(string dni);
    Task<ResultadoVentaDto> RegistrarAsync(int idUsuario, RegistrarVentaDto venta);
    Task<BoletaDto?> ObtenerBoletaAsync(int idVenta);
}
