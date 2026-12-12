
using System.ComponentModel.DataAnnotations;

namespace Impasto.Web.Models
{
    public class FiltroVentasViewModel : IValidatableObject
    {
        public DateTime? Desde { get; set; }

        public DateTime? Hasta { get; set; }

        [StringLength(100)]
        public string? Busqueda { get; set; }

        [RegularExpression(
            @"^(Efectivo|Yape/Plin|Tarjeta)$",
            ErrorMessage = "El método de pago no es válido.")]
        public string? MetodoPago { get; set; }

        [Range(1, int.MaxValue)]
        public int Pagina { get; set; } = 1;

        [Range(1, 50)]
        public int TamanioPagina { get; set; } = 5;

        public IEnumerable<ValidationResult> Validate(
            ValidationContext context)
        {
            if (Desde.HasValue && Hasta.HasValue &&
                Desde.Value.Date > Hasta.Value.Date)
            {
                yield return new ValidationResult(
                    "La fecha inicial no puede superar la fecha final.");
            }
        }
    }
}
