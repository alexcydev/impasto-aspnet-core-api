using System.ComponentModel.DataAnnotations;

namespace Impasto.Api.Dtos

{
    public class SolicitudLoginDto
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [StringLength(30, ErrorMessage = "El usuario no puede superar los 30 caracteres.")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clave es obligatoria.")]
        [StringLength(100, ErrorMessage = "La clave no puede superar los 100 caracteres.")]
        public string Clave { get; set; } = string.Empty;
    }
}
