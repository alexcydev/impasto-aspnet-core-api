namespace Impasto.Api.Models;

public class Categoria
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool TieneTamanio { get; set; }
}