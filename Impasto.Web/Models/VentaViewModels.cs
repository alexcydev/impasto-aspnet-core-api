namespace Impasto.Web.Models;

public class ProductoVentaViewModel
{
    public int IdProducto { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string? Tamanio { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }

    public string NombreCompleto => string.IsNullOrEmpty(Tamanio) ? Nombre : $"{Nombre} ({Tamanio})";
}

public class ClienteVentaViewModel
{
    public int IdCliente { get; set; }
    public string Dni { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
}

public class ItemVentaRequest
{
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
}

public class RegistrarVentaRequest
{
    public string TipoAtencion { get; set; } = string.Empty;
    public string MetodoPago { get; set; } = string.Empty;
    public decimal? MontoRecibido { get; set; }
    public string? Dni { get; set; }
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public List<ItemVentaRequest> Items { get; set; } = new();
}

public class ResultadoVentaViewModel
{
    public int IdVenta { get; set; }
    public string? NumeroBoleta { get; set; }
    public decimal Total { get; set; }
    public decimal? Vuelto { get; set; }
}

public class BoletaDetalleViewModel
{
    public int Cantidad { get; set; }
    public string Producto { get; set; } = string.Empty;
    public string? Tamanio { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }

    public string NombreCompleto => string.IsNullOrEmpty(Tamanio) ? Producto : $"{Producto} ({Tamanio})";
}

public class BoletaViewModel
{
    public int IdVenta { get; set; }
    public string NumeroBoleta { get; set; } = string.Empty;
    public DateTime FechaVenta { get; set; }
    public string TipoAtencion { get; set; } = string.Empty;
    public string MetodoPago { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Igv { get; set; }
    public decimal Total { get; set; }
    public decimal? MontoRecibido { get; set; }
    public decimal? Vuelto { get; set; }
    public string Dni { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Cajero { get; set; } = string.Empty;
    public List<BoletaDetalleViewModel> Detalle { get; set; } = new();
}
