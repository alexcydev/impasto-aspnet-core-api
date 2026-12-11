using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public interface IServicioProductos
{
    Task<ResultadoPaginado<ProductoViewModel>> ListarAsync(FiltroProductosViewModel filtro);
    Task<ProductoViewModel?> ObtenerAsync(int idProducto);
    Task<ResultadoOperacion> CrearAsync(ProductoFormViewModel modelo);
    Task<ResultadoOperacion> ActualizarAsync(ProductoFormViewModel modelo);
    Task<ResultadoOperacion> CambiarEstadoAsync(int idProducto, bool estado);
    Task<List<CategoriaViewModel>> ListarCategoriasAsync();
    Task<List<TamanioViewModel>> ListarTamaniosAsync();
}