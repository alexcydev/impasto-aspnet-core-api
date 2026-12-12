using System.Data;
using Impasto.Api.Dtos;
using Impasto.Api.Excepciones;
using Impasto.Api.Models;
using Microsoft.Data.SqlClient;

namespace Impasto.Api.Repositorios;

public class ProductoRepositorio : IProductoRepositorio
{
    private readonly string _cadenaConexion;

    public ProductoRepositorio(IConfiguration configuracion)
    {
        _cadenaConexion = configuracion.GetConnectionString("ConexionImpasto")
            ?? throw new InvalidOperationException("Falta la cadena de conexión ConexionImpasto.");
    }

    public async Task<(List<Producto> Elementos, int Total)> ListarAsync(FiltroProductosDto filtro)
    {
        var elementos = new List<Producto>();

        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ListarProductos");

        comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
            string.IsNullOrWhiteSpace(filtro.Nombre) ? (object)DBNull.Value : filtro.Nombre.Trim();
        comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = (object?)filtro.IdCategoria ?? DBNull.Value;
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
                elementos.Add(MapearProducto(lector));
            }
        }

        return (elementos, Convert.ToInt32(parametroTotal.Value));
    }

    public async Task<Producto?> ObtenerAsync(int idProducto)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ObtenerProducto");
        comando.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto;

        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();

        return await lector.ReadAsync() ? MapearProducto(lector) : null;
    }

    public async Task<int> InsertarAsync(GuardarProductoDto producto)
    {
        try
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = CrearComando(conexion, "usp_InsertarProducto");
            AgregarParametrosGuardar(comando, producto);

            await conexion.OpenAsync();
            return Convert.ToInt32(await comando.ExecuteScalarAsync());
        }
        catch (SqlException ex) when (ex.Number is >= 50001 and <= 50099)
        {
            throw new ReglaNegocioException(ex.Message, ex.Number);
        }
    }

    public async Task ActualizarAsync(int idProducto, GuardarProductoDto producto)
    {
        try
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = CrearComando(conexion, "usp_ActualizarProducto");
            comando.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto;
            AgregarParametrosGuardar(comando, producto);

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is >= 50001 and <= 50099)
        {
            throw new ReglaNegocioException(ex.Message, ex.Number);
        }
    }

    public async Task CambiarEstadoAsync(int idProducto, bool estado)
    {
        try
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = CrearComando(conexion, "usp_CambiarEstadoProducto");
            comando.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto;
            comando.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is >= 50001 and <= 50099)
        {
            throw new ReglaNegocioException(ex.Message, ex.Number);
        }
    }

    public async Task<List<Categoria>> ListarCategoriasAsync()
    {
        var categorias = new List<Categoria>();

        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ListarCategoriasProducto");

        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            categorias.Add(new Categoria
            {
                IdCategoria = lector.GetInt32(lector.GetOrdinal("IdCategoria")),
                Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                TieneTamanio = lector.GetBoolean(lector.GetOrdinal("TieneTamanio"))
            });
        }

        return categorias;
    }

    public async Task<List<Tamanio>> ListarTamaniosAsync()
    {
        var tamanios = new List<Tamanio>();

        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ListarTamanios");

        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            tamanios.Add(new Tamanio
            {
                IdTamanio = lector.GetInt32(lector.GetOrdinal("IdTamanio")),
                Nombre = lector.GetString(lector.GetOrdinal("Nombre"))
            });
        }

        return tamanios;
    }

    private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento)
    {
        return new SqlCommand(procedimiento, conexion)
        {
            CommandType = CommandType.StoredProcedure
        };
    }

    private static void AgregarParametrosGuardar(SqlCommand comando, GuardarProductoDto producto)
    {
        comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = producto.IdCategoria;
        comando.Parameters.Add("@IdTamanio", SqlDbType.Int).Value = (object?)producto.IdTamanio ?? DBNull.Value;
        comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = producto.Nombre.Trim();
        comando.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
            string.IsNullOrWhiteSpace(producto.Descripcion) ? (object)DBNull.Value : producto.Descripcion.Trim();
        comando.Parameters.Add(new SqlParameter("@Precio", SqlDbType.Decimal)
        {
            Precision = 10,
            Scale = 2,
            Value = producto.Precio
        });
        comando.Parameters.Add("@Stock", SqlDbType.Int).Value = producto.Stock;
        comando.Parameters.Add("@Estado", SqlDbType.Bit).Value = producto.Estado;
    }

    private static Producto MapearProducto(SqlDataReader lector)
    {
        var posTamanio = lector.GetOrdinal("IdTamanio");
        var posNombreTamanio = lector.GetOrdinal("Tamanio");
        var posDescripcion = lector.GetOrdinal("Descripcion");

        return new Producto
        {
            IdProducto = lector.GetInt32(lector.GetOrdinal("IdProducto")),
            IdCategoria = lector.GetInt32(lector.GetOrdinal("IdCategoria")),
            Categoria = lector.GetString(lector.GetOrdinal("Categoria")),
            IdTamanio = lector.IsDBNull(posTamanio) ? null : lector.GetInt32(posTamanio),
            Tamanio = lector.IsDBNull(posNombreTamanio) ? null : lector.GetString(posNombreTamanio),
            Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
            Descripcion = lector.IsDBNull(posDescripcion) ? null : lector.GetString(posDescripcion),
            Precio = lector.GetDecimal(lector.GetOrdinal("Precio")),
            Stock = lector.GetInt32(lector.GetOrdinal("Stock")),
            Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
        };
    }
}