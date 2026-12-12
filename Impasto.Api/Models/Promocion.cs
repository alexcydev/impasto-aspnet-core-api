namespace Impasto.Api.Models;

public class Promocion
{
    public int IdPromocion { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public bool Estado { get; set; }
    public decimal PrecioReferencial { get; set; }
    public int Stock { get; set; }
    public List<ComponentePromocion> Componentes { get; set; } = new();
}