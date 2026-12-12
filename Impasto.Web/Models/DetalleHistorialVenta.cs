
namespace Impasto.Web.Models
{
    public class DetalleHistorialVenta
    {
        public string Producto { get; set; } = string.Empty;

        public string? Tamanio { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}
