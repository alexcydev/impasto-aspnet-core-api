using System.ComponentModel.DataAnnotations;

namespace Impasto.Api.Dtos;

public class ProductoVentaDto
{
    public int IdProducto { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string? Tamanio { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

public class ClienteDto
{
    public int IdCliente { get; set; }
    public string Dni { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
}

public class ItemVentaDto
{
    [Range(1, int.MaxValue)]
    public int IdProducto { get; set; }

    [Range(1, 20)]
    public int Cantidad { get; set; }
}

public class RegistrarVentaDto
{
    [Required]
    public string TipoAtencion { get; set; } = string.Empty;

    [Required]
    public string MetodoPago { get; set; } = string.Empty;

    public decimal? MontoRecibido { get; set; }

    [StringLength(8)]
    public string? Dni { get; set; }

    [StringLength(60)]
    public string? Nombres { get; set; }

    [StringLength(60)]
    public string? Apellidos { get; set; }

    [Required, MinLength(1)]
    public List<ItemVentaDto> Items { get; set; } = new();
}

public class ResultadoVentaDto
{
    public int IdVenta { get; set; }
    public string? NumeroBoleta { get; set; }
    public decimal Total { get; set; }
    public decimal? Vuelto { get; set; }
}

public class BoletaDetalleDto
{
    public int Cantidad { get; set; }
    public string Producto { get; set; } = string.Empty;
    public string? Tamanio { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class BoletaDto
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
    public List<BoletaDetalleDto> Detalle { get; set; } = new();
}
