namespace Impasto.Web.Models;

public class PromocionViewModel
{
    public int IdPromocion { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public bool Estado { get; set; }
    public decimal PrecioReferencial { get; set; }
    public int Stock { get; set; }
    public List<ComponentePromocionViewModel> Componentes { get; set; } = new();
    public decimal Ahorro => PrecioReferencial - Precio;
    public decimal PorcentajeAhorro => PrecioReferencial > 0 ? Ahorro / PrecioReferencial : 0;
}