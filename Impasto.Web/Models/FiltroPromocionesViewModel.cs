namespace Impasto.Web.Models;

public class FiltroPromocionesViewModel
{
    public string? Nombre { get; set; }
    public bool? Estado { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanioPagina { get; set; } = 5;
}