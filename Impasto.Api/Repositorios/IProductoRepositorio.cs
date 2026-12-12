using Impasto.Api.Dtos;
using Impasto.Api.Models;

namespace Impasto.Api.Repositorios;

public interface IProductoRepositorio
{
    Task<(List<Producto> Elementos, int Total)> ListarAsync(FiltroProductosDto filtro);
    Task<Producto?> ObtenerAsync(int idProducto);
    Task<int> InsertarAsync(GuardarProductoDto producto);
    Task ActualizarAsync(int idProducto, GuardarProductoDto producto);
    Task CambiarEstadoAsync(int idProducto, bool estado);
    Task<List<Categoria>> ListarCategoriasAsync();
    Task<List<Tamanio>> ListarTamaniosAsync();
}