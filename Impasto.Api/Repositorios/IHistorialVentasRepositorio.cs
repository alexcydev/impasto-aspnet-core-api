
using Impasto.Api.Dtos;
using Impasto.Api.Models;
using Impasto.Api.Models.Impasto.Api.Models;

namespace Impasto.Api.Repositorios
{
    public interface IHistorialVentasRepositorio
    {
        Task<ResultadoPaginadoDto<HistorialVenta>> ListarAsync(
            FiltroVentasDto filtro);

        Task<HistorialVenta?> ObtenerPorIdAsync(int idVenta);
    }
}
