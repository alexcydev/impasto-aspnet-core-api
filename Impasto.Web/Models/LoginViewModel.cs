using System.ComponentModel.DataAnnotations;

namespace Impasto.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(30, ErrorMessage = "El usuario no puede superar los 30 caracteres.")]
    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [StringLength(100, ErrorMessage = "La clave no puede superar los 100 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Clave")]
    public string Clave { get; set; } = string.Empty;
}