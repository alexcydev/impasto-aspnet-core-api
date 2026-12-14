using System.Security.Claims;
using System.Text.RegularExpressions;
using Impasto.Api.Dtos;
using Impasto.Api.Excepciones;
using Impasto.Api.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VentasController : ControllerBase
{
    private readonly IVentaRepositorio _ventaRepositorio;

    public VentasController(IVentaRepositorio ventaRepositorio)
    {
        _ventaRepositorio = ventaRepositorio;
    }

    [HttpGet("productos")]
    public async Task<ActionResult<List<ProductoVentaDto>>> ListarProductos()
    {
        return Ok(await _ventaRepositorio.ListarProductosAsync());
    }

    [HttpGet("clientes/{dni}")]
    public async Task<ActionResult<ClienteDto>> BuscarCliente(string dni)
    {
        if (!Regex.IsMatch(dni, @"^\d{8}$"))
        {
            return BadRequest(new { mensaje = "El DNI debe tener 8 dígitos." });
        }

        var cliente = await _ventaRepositorio.BuscarClienteAsync(dni);

        if (cliente is null)
        {
            return NotFound(new { mensaje = "Cliente no registrado." });
        }

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ResultadoVentaDto>> Registrar([FromBody] RegistrarVentaDto datos)
    {
        var idUsuario = ObtenerIdUsuario();

        if (idUsuario is null)
        {
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
        }

        try
        {
            var resultado = await _ventaRepositorio.RegistrarAsync(idUsuario.Value, datos);
            return Ok(resultado);
        }
        catch (ReglaNegocioException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:int}/boleta")]
    public async Task<ActionResult<BoletaDto>> ObtenerBoleta(int id)
    {
        var boleta = await _ventaRepositorio.ObtenerBoletaAsync(id);

        if (boleta is null)
        {
            return NotFound(new { mensaje = "La boleta no existe." });
        }

        return Ok(boleta);
    }

    private int? ObtenerIdUsuario()
    {
        var valor = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value
            ?? User.FindFirst("IdUsuario")?.Value
            ?? User.FindFirst("id")?.Value;

        return int.TryParse(valor, out var id) ? id : null;
    }
}
