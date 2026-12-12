namespace Impasto.Web.Models;

public class ComponentePromocionViewModel
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Tamanio { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int Stock { get; set; }
    public bool Estado { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}