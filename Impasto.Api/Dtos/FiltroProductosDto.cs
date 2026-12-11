using System.ComponentModel.DataAnnotations;

namespace Impasto.Api.Dtos;

public class FiltroProductosDto
{
    [StringLength(100)]
    public string? Nombre { get; set; }

    public int? IdCategoria { get; set; }

    public bool? Estado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor a 0.")]
    public int Pagina { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "El tamaño de página debe estar entre 1 y 50.")]
    public int TamanioPagina { get; set; } = 5;
}