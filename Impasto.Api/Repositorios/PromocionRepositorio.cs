using System.Data;
using Impasto.Api.Dtos;
using Impasto.Api.Excepciones;
using Impasto.Api.Models;
using Microsoft.Data.SqlClient;

namespace Impasto.Api.Repositorios;

public class PromocionRepositorio : IPromocionRepositorio
{
    private readonly string _cadenaConexion;

    public PromocionRepositorio(IConfiguration configuracion)
    {
        _cadenaConexion = configuracion.GetConnectionString("ConexionImpasto")
            ?? throw new InvalidOperationException("Falta la cadena de conexión ConexionImpasto.");
    }

    public async Task<(List<Promocion> Elementos, int Total)> ListarAsync(FiltroPromocionesDto filtro)
    {
        var elementos = new List<Promocion>();

        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ListarPromociones");

        comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
            string.IsNullOrWhiteSpace(filtro.Nombre) ? (object)DBNull.Value : filtro.Nombre.Trim();
        comando.Parameters.Add("@Estado", SqlDbType.Bit).Value = (object?)filtro.Estado ?? DBNull.Value;
        comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = filtro.Pagina;
        comando.Parameters.Add("@TamanioPagina", SqlDbType.Int).Value = filtro.TamanioPagina;

        var parametroTotal = comando.Parameters.Add("@TotalRegistros", SqlDbType.Int);
        parametroTotal.Direction = ParameterDirection.Output;

        await conexion.OpenAsync();

        using (var lector = await comando.ExecuteReaderAsync())
        {
            while (await lector.ReadAsync())
            {
                elementos.Add(MapearPromocion(lector));
            }
        }

        return (elementos, Convert.ToInt32(parametroTotal.Value));
    }

    public async Task<Promocion?> ObtenerAsync(int idPromocion)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ObtenerPromocion");
        comando.Parameters.Add("@IdPromocion", SqlDbType.Int).Value = idPromocion;

        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        var promocion = MapearPromocion(lector);

        if (await lector.NextResultAsync())
        {
            while (await lector.ReadAsync())
            {
                promocion.Componentes.Add(MapearComponente(lector));
            }
        }

        return promocion;
    }

    public async Task CambiarEstadoAsync(int idPromocion, bool estado)
    {
        try
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = CrearComando(conexion, "usp_CambiarEstadoPromocion");
            comando.Parameters.Add("@IdPromocion", SqlDbType.Int).Value = idPromocion;
            comando.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is >= 50001 and <= 50099)
        {
            throw new ReglaNegocioException(ex.Message, ex.Number);
        }
    }

    private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento)
    {
        return new SqlCommand(procedimiento, conexion)
        {
            CommandType = CommandType.StoredProcedure
        };
    }

    private static Promocion MapearPromocion(SqlDataReader lector)
    {
        var posDescripcion = lector.GetOrdinal("Descripcion");

        return new Promocion
        {
            IdPromocion = lector.GetInt32(lector.GetOrdinal("IdPromocion")),
            Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
            Descripcion = lector.IsDBNull(posDescripcion) ? null : lector.GetString(posDescripcion),
            Precio = lector.GetDecimal(lector.GetOrdinal("Precio")),
            Estado = lector.GetBoolean(lector.GetOrdinal("Estado")),
            PrecioReferencial = lector.GetDecimal(lector.GetOrdinal("PrecioReferencial")),
            Stock = lector.GetInt32(lector.GetOrdinal("Stock"))
        };
    }

    private static ComponentePromocion MapearComponente(SqlDataReader lector)
    {
        var posTamanio = lector.GetOrdinal("Tamanio");

        return new ComponentePromocion
        {
            IdProducto = lector.GetInt32(lector.GetOrdinal("IdProducto")),
            Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
            Tamanio = lector.IsDBNull(posTamanio) ? null : lector.GetString(posTamanio),
            Categoria = lector.GetString(lector.GetOrdinal("Categoria")),
            Cantidad = lector.GetInt32(lector.GetOrdinal("Cantidad")),
            PrecioUnitario = lector.GetDecimal(lector.GetOrdinal("PrecioUnitario")),
            Stock = lector.GetInt32(lector.GetOrdinal("Stock")),
            Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
        };
    }
}