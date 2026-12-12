
using Impasto.Web.Models;

namespace Impasto.Web.Servicios
{
    public interface IServicioHistorialVentas
    {
        Task<ResultadoPaginado<HistorialVenta>> ListarAsync(
            FiltroVentasViewModel filtro);

        Task<HistorialVenta?> ObtenerAsync(int id);
    }
}
