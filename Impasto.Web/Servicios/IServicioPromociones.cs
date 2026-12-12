using Impasto.Web.Models;

namespace Impasto.Web.Servicios;

public interface IServicioPromociones
{
    Task<ResultadoPaginado<PromocionViewModel>> ListarAsync(FiltroPromocionesViewModel filtro);
    Task<PromocionViewModel?> ObtenerAsync(int idPromocion);
    Task<ResultadoOperacion> CambiarEstadoAsync(int idPromocion, bool estado);
}