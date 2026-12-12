namespace Impasto.Web.Models;

public class CategoriaViewModel
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool TieneTamanio { get; set; }
}