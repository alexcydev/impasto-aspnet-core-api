
using Impasto.Api.Dtos;
using Impasto.Api.Models;
using Impasto.Api.Models.Impasto.Api.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Impasto.Api.Repositorios
{
    public class HistorialVentasRepositorio
        : IHistorialVentasRepositorio
    {
        private readonly string _cadenaConexion;

        public HistorialVentasRepositorio(
            IConfiguration configuration)
        {
            _cadenaConexion = configuration
                .GetConnectionString("ConexionImpasto")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión.");
        }

        public async Task<ResultadoPaginadoDto<HistorialVenta>>
            ListarAsync(FiltroVentasDto filtro)
        {
            var ventas = new List<HistorialVenta>();

            using var conexion =
                new SqlConnection(_cadenaConexion);

            using var comando = new SqlCommand(
                "usp_ListarHistorialVentas", conexion);

            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@Desde", SqlDbType.Date)
                .Value = (object?)filtro.Desde?.Date
                    ?? DBNull.Value;

            comando.Parameters.Add("@Hasta", SqlDbType.Date)
                .Value = (object?)filtro.Hasta?.Date
                    ?? DBNull.Value;

            comando.Parameters.Add(
                "@Busqueda", SqlDbType.NVarChar, 100)
                .Value = string.IsNullOrWhiteSpace(filtro.Busqueda)
                    ? DBNull.Value
                    : filtro.Busqueda.Trim();

            comando.Parameters.Add(
                "@MetodoPago", SqlDbType.VarChar, 10)
                .Value = string.IsNullOrWhiteSpace(filtro.MetodoPago)
                    ? DBNull.Value
                    : filtro.MetodoPago.Trim();

            comando.Parameters.Add("@Pagina", SqlDbType.Int)
                .Value = filtro.Pagina;

            comando.Parameters.Add("@TamanioPagina", SqlDbType.Int)
                .Value = filtro.TamanioPagina;

            var parametroTotal = comando.Parameters.Add(
                "@TotalRegistros", SqlDbType.Int);

            parametroTotal.Direction = ParameterDirection.Output;

            await conexion.OpenAsync();

            using (var lector = await comando.ExecuteReaderAsync())
            {
                while (await lector.ReadAsync())
                {
                    ventas.Add(MapearVenta(lector));
                }
            }

            return new ResultadoPaginadoDto<HistorialVenta>
            {
                Elementos = ventas,
                TotalRegistros = Convert.ToInt32(
                    parametroTotal.Value),
                Pagina = filtro.Pagina,
                TamanioPagina = filtro.TamanioPagina
            };
        }

        public async Task<HistorialVenta?> ObtenerPorIdAsync(
            int idVenta)
        {
            using var conexion =
                new SqlConnection(_cadenaConexion);

            using var comando = new SqlCommand(
                "usp_ObtenerHistorialVenta", conexion);

            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@IdVenta", SqlDbType.Int)
                .Value = idVenta;

            await conexion.OpenAsync();

            using var lector = await comando.ExecuteReaderAsync();

            if (!await lector.ReadAsync())
            {
                return null;
            }

            var venta = MapearVenta(lector);

            if (await lector.NextResultAsync())
            {
                while (await lector.ReadAsync())
                {
                    venta.Detalles.Add(new DetalleHistorialVenta
                    {
                        Producto = lector.GetString(
                            lector.GetOrdinal("Producto")),

                        Tamanio = LeerTextoNullable(
                            lector, "Tamanio"),

                        Cantidad = Convert.ToInt32(
                            lector["Cantidad"]),

                        PrecioUnitario = lector.GetDecimal(
                            lector.GetOrdinal("PrecioUnitario")),

                        Subtotal = lector.GetDecimal(
                            lector.GetOrdinal("Subtotal"))
                    });
                }
            }

            return venta;
        }

        private static HistorialVenta MapearVenta(
            SqlDataReader lector)
        {
            return new HistorialVenta
            {
                IdVenta = lector.GetInt32(
                    lector.GetOrdinal("IdVenta")),

                NumeroBoleta = LeerTextoNullable(
                    lector, "NumeroBoleta"),

                FechaVenta = lector.GetDateTime(
                    lector.GetOrdinal("FechaVenta")),

                Cliente = lector.GetString(
                    lector.GetOrdinal("Cliente")),

                Dni = LeerTextoNullable(lector, "Dni"),

                Cajero = lector.GetString(
                    lector.GetOrdinal("Cajero")),

                TipoAtencion = lector.GetString(
                    lector.GetOrdinal("TipoAtencion")),

                MetodoPago = lector.GetString(
                    lector.GetOrdinal("MetodoPago")),

                Subtotal = lector.GetDecimal(
                    lector.GetOrdinal("Subtotal")),

                Igv = lector.GetDecimal(
                    lector.GetOrdinal("Igv")),

                Total = lector.GetDecimal(
                    lector.GetOrdinal("Total"))
            };
        }

        private static string? LeerTextoNullable(
            SqlDataReader lector, string columna)
        {
            int indice = lector.GetOrdinal(columna);

            return lector.IsDBNull(indice)
                ? null
                : lector.GetString(indice);
        }
    }
}
