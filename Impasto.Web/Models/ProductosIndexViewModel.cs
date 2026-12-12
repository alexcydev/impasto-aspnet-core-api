namespace Impasto.Web.Models;

public class ProductosIndexViewModel
{
    public FiltroProductosViewModel Filtro { get; set; } = new();
    public ResultadoPaginado<ProductoViewModel> Resultado { get; set; } = new();
    public List<CategoriaViewModel> Categorias { get; set; } = new();
}