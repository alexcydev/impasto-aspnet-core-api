using System.ComponentModel.DataAnnotations;

namespace Impasto.Api.Dtos;

public class GuardarProductoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
    public int IdCategoria { get; set; }

    public int? IdTamanio { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0.01", "9999.99", ErrorMessage = "El precio debe estar entre 0.01 y 9999.99.")]
    public decimal Precio { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock debe estar entre 0 y 100000.")]
    public int Stock { get; set; }

    public bool Estado { get; set; } = true;
}