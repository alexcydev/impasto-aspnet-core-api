using Impasto.Api.Dtos;
using Impasto.Api.Models;

namespace Impasto.Api.Repositorios;

public interface IPromocionRepositorio
{
    Task<(List<Promocion> Elementos, int Total)> ListarAsync(FiltroPromocionesDto filtro);
    Task<Promocion?> ObtenerAsync(int idPromocion);
    Task CambiarEstadoAsync(int idPromocion, bool estado);
}