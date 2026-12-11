using Impasto.Api.Models;

namespace Impasto.Api.Servicios;

public interface IServicioToken
{
    (string Token, DateTime ExpiraEn) GenerarToken(Usuario usuario);
}