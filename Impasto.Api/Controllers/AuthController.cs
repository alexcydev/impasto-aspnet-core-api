using Impasto.Api.Dtos;
using Impasto.Api.Repositorios;
using Impasto.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IServicioToken _servicioToken;

    public AuthController(IUsuarioRepositorio usuarioRepositorio, IServicioToken servicioToken)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _servicioToken = servicioToken;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<RespuestaLoginDto>> Login([FromBody] SolicitudLoginDto solicitud)
    {
        var usuario = await _usuarioRepositorio.ValidarLoginAsync(solicitud.NombreUsuario, solicitud.Clave);

        if (usuario is null)
        {
            return Unauthorized(new { mensaje = "Usuario o clave incorrectos." });
        }

        var (token, expiraEn) = _servicioToken.GenerarToken(usuario);

        return Ok(new RespuestaLoginDto
        {
            Token = token,
            ExpiraEn = expiraEn,
            NombreUsuario = usuario.NombreUsuario,
            NombreCompleto = usuario.NombreCompleto
        });
    }
}