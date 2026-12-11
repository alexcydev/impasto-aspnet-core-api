using System.Data;
using Impasto.Api.Models;
using Microsoft.Data.SqlClient;


namespace Impasto.Api.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _cadenaConexion;

        public UsuarioRepositorio(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("ConexionImpasto")
                ?? throw new InvalidOperationException("Falta la cadena de conexión ConexionImpasto.");
        }

        public async Task<Usuario?> ValidarLoginAsync(string nombreUsuario, string clave)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ValidarLogin", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 30).Value = nombreUsuario;
            comando.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = clave;

            await conexion.OpenAsync();
            using var lector = await comando.ExecuteReaderAsync();

            if (!await lector.ReadAsync())
            {
                return null;
            }

            return new Usuario
            {
                IdUsuario = lector.GetInt32(lector.GetOrdinal("IdUsuario")),
                NombreUsuario = lector.GetString(lector.GetOrdinal("NombreUsuario")),
                NombreCompleto = lector.GetString(lector.GetOrdinal("NombreCompleto"))
            };
        }
    }
}
