
using Impasto.Api.Dtos;
using Impasto.Api.Models;
using Impasto.Api.Models.Impasto.Api.Models;
using Impasto.Api.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class HistorialVentasController : ControllerBase
    {
        private readonly IHistorialVentasRepositorio _repositorio;

        public HistorialVentasController(
            IHistorialVentasRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]
        public async Task<ActionResult<
            ResultadoPaginadoDto<HistorialVenta>>> Listar(
            [FromQuery] FiltroVentasDto filtro)
        {
            var resultado = await _repositorio.ListarAsync(filtro);

            return Ok(resultado);
        }

        [HttpGet("{idVenta:int}")]
        public async Task<ActionResult<HistorialVenta>> ObtenerPorId(
            int idVenta)
        {
            if (idVenta <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "El identificador de venta no es válido."
                });
            }

            var venta = await _repositorio.ObtenerPorIdAsync(idVenta);

            if (venta == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la venta solicitada."
                });
            }

            return Ok(venta);
        }
    }
}
