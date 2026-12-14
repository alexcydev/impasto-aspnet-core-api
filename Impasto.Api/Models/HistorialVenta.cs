namespace Impasto.Api.Models
{

    namespace Impasto.Api.Models
    {
        public class HistorialVenta
        {
            public int IdVenta { get; set; }

            public string? NumeroBoleta { get; set; }

            public DateTime FechaVenta { get; set; }

            public string Cliente { get; set; } = string.Empty;

            public string? Dni { get; set; }

            public string Cajero { get; set; } = string.Empty;

            public string TipoAtencion { get; set; } = string.Empty;

            public string MetodoPago { get; set; } = string.Empty;

            public decimal Subtotal { get; set; }

            public decimal Igv { get; set; }

            public decimal Total { get; set; }

            public List<DetalleHistorialVenta> Detalles { get; set; } = new();
        }
    }

}
