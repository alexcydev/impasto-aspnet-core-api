using Impasto.Api.Dtos;
using Impasto.Api.Excepciones;
using Impasto.Api.Models;
using Impasto.Api.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PromocionesController : ControllerBase
{
    private readonly IPromocionRepositorio _promocionRepositorio;

    public PromocionesController(IPromocionRepositorio promocionRepositorio)
    {
        _promocionRepositorio = promocionRepositorio;
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginadoDto<Promocion>>> Listar([FromQuery] FiltroPromocionesDto filtro)
    {
        var (elementos, total) = await _promocionRepositorio.ListarAsync(filtro);

        return Ok(new ResultadoPaginadoDto<Promocion>
        {
            Elementos = elementos,
            TotalRegistros = total,
            Pagina = filtro.Pagina,
            TamanioPagina = filtro.TamanioPagina
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Promocion>> Obtener(int id)
    {
        var promocion = await _promocionRepositorio.ObtenerAsync(id);

        if (promocion is null)
        {
            return NotFound(new { mensaje = "La promoción no existe." });
        }

        return Ok(promocion);
    }

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoDto datos)
    {
        try
        {
            await _promocionRepositorio.CambiarEstadoAsync(id, datos.Estado);
            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return ex.Codigo == 50011
                ? NotFound(new { mensaje = ex.Message })
                : BadRequest(new { mensaje = ex.Message });
        }
    }
}