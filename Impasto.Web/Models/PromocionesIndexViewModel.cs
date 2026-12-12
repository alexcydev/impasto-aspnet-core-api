namespace Impasto.Web.Models;

public class PromocionesIndexViewModel
{
    public FiltroPromocionesViewModel Filtro { get; set; } = new();
    public ResultadoPaginado<PromocionViewModel> Resultado { get; set; } = new();
}