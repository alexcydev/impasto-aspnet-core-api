namespace Impasto.Web.Models;

public class ResultadoPaginado<T>
{
    public List<T> Elementos { get; set; } = new();
    public int TotalRegistros { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanioPagina { get; set; } = 5;
    public int TotalPaginas { get; set; }
}