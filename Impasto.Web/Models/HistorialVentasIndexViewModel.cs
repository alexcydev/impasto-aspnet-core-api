
namespace Impasto.Web.Models
{
    public class HistorialVentasIndexViewModel
    {
        public FiltroVentasViewModel Filtro { get; set; } = new();

        public ResultadoPaginado<HistorialVenta> Resultado
        {
            get;
            set;
        } = new();
    }
}
