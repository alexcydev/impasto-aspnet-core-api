namespace Impasto.Web.Models;

public class ProductoViewModel
{
    public int IdProducto { get; set; }
    public int IdCategoria { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public int? IdTamanio { get; set; }
    public string? Tamanio { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public bool Estado { get; set; }
}