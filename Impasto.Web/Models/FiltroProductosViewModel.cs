using System.ComponentModel.DataAnnotations;

namespace Impasto.Web.Models;

public class FiltroProductosViewModel
{
    [Display(Name = "Nombre")]
    public string? Nombre { get; set; }

    [Display(Name = "Categoría")]
    public int? IdCategoria { get; set; }

    [Display(Name = "Estado")]
    public bool? Estado { get; set; }

    public int Pagina { get; set; } = 1;
    public int TamanioPagina { get; set; } = 5;
}