using System.ComponentModel.DataAnnotations;

namespace Impasto.Web.Models;

public class ProductoFormViewModel
{
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
    [Display(Name = "Categoría")]
    public int IdCategoria { get; set; }

    [Display(Name = "Tamaño")]
    public int? IdTamanio { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0.01", "9999.99", ErrorMessage = "El precio debe estar entre 0.01 y 9999.99.")]
    [Display(Name = "Precio (S/)")]
    public decimal Precio { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock debe estar entre 0 y 100000.")]
    [Display(Name = "Stock")]
    public int Stock { get; set; }

    [Display(Name = "Activo")]
    public bool Estado { get; set; } = true;

    public List<CategoriaViewModel> Categorias { get; set; } = new();
    public List<TamanioViewModel> Tamanios { get; set; } = new();
}