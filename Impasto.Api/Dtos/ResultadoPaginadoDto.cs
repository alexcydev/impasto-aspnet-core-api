namespace Impasto.Api.Dtos;

public class ResultadoPaginadoDto<T>
{
    public List<T> Elementos { get; set; } = new();
    public int TotalRegistros { get; set; }
    public int Pagina { get; set; }
    public int TamanioPagina { get; set; }
    public int TotalPaginas => TamanioPagina <= 0
        ? 0
        : (int)Math.Ceiling(TotalRegistros / (double)TamanioPagina);
}