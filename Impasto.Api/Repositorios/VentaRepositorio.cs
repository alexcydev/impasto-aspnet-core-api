using System.Data;
using System.Text.Json;
using Impasto.Api.Dtos;
using Impasto.Api.Excepciones;
using Microsoft.Data.SqlClient;

namespace Impasto.Api.Repositorios;

public class VentaRepositorio : IVentaRepositorio
{
    private readonly string _cadenaConexion;

    public VentaRepositorio(IConfiguration configuracion)
    {
        _cadenaConexion = configuracion.GetConnectionString("ConexionImpasto")
            ?? throw new InvalidOperationException("Falta la cadena de conexión ConexionImpasto.");
    }

    public async Task<List<ProductoVentaDto>> ListarProductosAsync()
    {
        var productos = new List<ProductoVentaDto>();

        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ListarProductosVenta");

        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();

        var posTamanio = lector.GetOrdinal("Tamanio");

        while (await lector.ReadAsync())
        {
            productos.Add(new ProductoVentaDto
            {
                IdProducto = lector.GetInt32(lector.GetOrdinal("IdProducto")),
                Categoria = lector.GetString(lector.GetOrdinal("Categoria")),
                Tamanio = lector.IsDBNull(posTamanio) ? null : lector.GetString(posTamanio),
                Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                Precio = lector.GetDecimal(lector.GetOrdinal("Precio")),
                Stock = lector.GetInt32(lector.GetOrdinal("Stock"))
            });
        }

        return productos;
    }

    public async Task<ClienteDto?> BuscarClienteAsync(string dni)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_BuscarClientePorDni");
        comando.Parameters.Add("@Dni", SqlDbType.Char, 8).Value = dni;

        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return new ClienteDto
        {
            IdCliente = lector.GetInt32(lector.GetOrdinal("IdCliente")),
            Dni = lector.GetString(lector.GetOrdinal("Dni")).Trim(),
            Nombres = lector.GetString(lector.GetOrdinal("Nombres")),
            Apellidos = lector.GetString(lector.GetOrdinal("Apellidos"))
        };
    }

    public async Task<ResultadoVentaDto> RegistrarAsync(int idUsuario, RegistrarVentaDto venta)
    {
        try
        {
            var detalleJson = JsonSerializer.Serialize(
                venta.Items.Select(i => new { idProducto = i.IdProducto, cantidad = i.Cantidad }));

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = CrearComando(conexion, "usp_RegistrarVenta");

            comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
            comando.Parameters.Add("@TipoAtencion", SqlDbType.VarChar, 12).Value = venta.TipoAtencion;
            comando.Parameters.Add("@MetodoPago", SqlDbType.VarChar, 10).Value = venta.MetodoPago;
            comando.Parameters.Add(new SqlParameter("@MontoRecibido", SqlDbType.Decimal)
            {
                Precision = 10,
                Scale = 2,
                Value = (object?)venta.MontoRecibido ?? DBNull.Value
            });
            comando.Parameters.Add("@Dni", SqlDbType.Char, 8).Value =
                string.IsNullOrWhiteSpace(venta.Dni) ? DBNull.Value : venta.Dni.Trim();
            comando.Parameters.Add("@Nombres", SqlDbType.NVarChar, 60).Value =
                string.IsNullOrWhiteSpace(venta.Nombres) ? DBNull.Value : venta.Nombres.Trim();
            comando.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 60).Value =
                string.IsNullOrWhiteSpace(venta.Apellidos) ? DBNull.Value : venta.Apellidos.Trim();
            comando.Parameters.Add("@DetalleJson", SqlDbType.NVarChar, -1).Value = detalleJson;

            await conexion.OpenAsync();
            using var lector = await comando.ExecuteReaderAsync();
            await lector.ReadAsync();

            var posBoleta = lector.GetOrdinal("NumeroBoleta");
            var posVuelto = lector.GetOrdinal("Vuelto");

            return new ResultadoVentaDto
            {
                IdVenta = lector.GetInt32(lector.GetOrdinal("IdVenta")),
                NumeroBoleta = lector.IsDBNull(posBoleta) ? null : lector.GetString(posBoleta),
                Total = lector.GetDecimal(lector.GetOrdinal("Total")),
                Vuelto = lector.IsDBNull(posVuelto) ? null : lector.GetDecimal(posVuelto)
            };
        }
        catch (SqlException ex) when (ex.Number is >= 50101 and <= 50199)
        {
            throw new ReglaNegocioException(ex.Message, ex.Number);
        }
    }

    public async Task<BoletaDto?> ObtenerBoletaAsync(int idVenta)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ObtenerBoleta");
        comando.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVenta;

        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        var posMonto = lector.GetOrdinal("MontoRecibido");
        var posVuelto = lector.GetOrdinal("Vuelto");

        var boleta = new BoletaDto
        {
            IdVenta = lector.GetInt32(lector.GetOrdinal("IdVenta")),
            NumeroBoleta = lector.GetString(lector.GetOrdinal("NumeroBoleta")),
            FechaVenta = lector.GetDateTime(lector.GetOrdinal("FechaVenta")),
            TipoAtencion = lector.GetString(lector.GetOrdinal("TipoAtencion")),
            MetodoPago = lector.GetString(lector.GetOrdinal("MetodoPago")),
            Subtotal = lector.GetDecimal(lector.GetOrdinal("Subtotal")),
            Igv = lector.GetDecimal(lector.GetOrdinal("Igv")),
            Total = lector.GetDecimal(lector.GetOrdinal("Total")),
            MontoRecibido = lector.IsDBNull(posMonto) ? null : lector.GetDecimal(posMonto),
            Vuelto = lector.IsDBNull(posVuelto) ? null : lector.GetDecimal(posVuelto),
            Dni = lector.GetString(lector.GetOrdinal("Dni")).Trim(),
            Nombres = lector.GetString(lector.GetOrdinal("Nombres")),
            Apellidos = lector.GetString(lector.GetOrdinal("Apellidos")),
            Cajero = lector.GetString(lector.GetOrdinal("Cajero"))
        };

        await lector.NextResultAsync();

        var posTamanio = lector.GetOrdinal("Tamanio");

        while (await lector.ReadAsync())
        {
            boleta.Detalle.Add(new BoletaDetalleDto
            {
                Cantidad = lector.GetInt32(lector.GetOrdinal("Cantidad")),
                Producto = lector.GetString(lector.GetOrdinal("Producto")),
                Tamanio = lector.IsDBNull(posTamanio) ? null : lector.GetString(posTamanio),
                PrecioUnitario = lector.GetDecimal(lector.GetOrdinal("PrecioUnitario")),
                Subtotal = lector.GetDecimal(lector.GetOrdinal("Subtotal"))
            });
        }

        return boleta;
    }

    private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento)
    {
        return new SqlCommand(procedimiento, conexion)
        {
            CommandType = CommandType.StoredProcedure
        };
    }
}
