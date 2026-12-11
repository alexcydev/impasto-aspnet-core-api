using Impasto.Api.Models;

namespace Impasto.Api.Repositorios
{
    public interface IUsuarioRepositorio
    {
        Task<Usuario?> ValidarLoginAsync(string nombreUsuario, string clave);
    }
}
