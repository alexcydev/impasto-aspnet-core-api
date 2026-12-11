using Impasto.Api.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Impasto.Api.Servicios;

public class ServicioToken : IServicioToken
{
    private readonly IConfiguration _configuracion;

    public ServicioToken(IConfiguration configuracion)
    {
        _configuracion = configuracion;
    }

    public (string Token, DateTime ExpiraEn) GenerarToken(Usuario usuario)
    {
        var clave = _configuracion["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(clave))
        {
            throw new InvalidOperationException("Falta configurar Jwt:Key.");
        }

        var minutos = _configuracion.GetValue<int>("Jwt:ExpiracionMinutos");
        var expiraEn = DateTime.UtcNow.AddMinutes(minutos);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreUsuario),
            new Claim("nombreCompleto", usuario.NombreCompleto)
        };

        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuracion["Jwt:Issuer"],
            audience: _configuracion["Jwt:Audience"],
            claims: claims,
            expires: expiraEn,
            signingCredentials: credenciales);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiraEn);
    }
}