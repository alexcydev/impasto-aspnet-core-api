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
public class ProductosController : ControllerBase
{
    private readonly IProductoRepositorio _productoRepositorio;

    public ProductosController(IProductoRepositorio productoRepositorio)
    {
        _productoRepositorio = productoRepositorio;
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginadoDto<Producto>>> Listar([FromQuery] FiltroProductosDto filtro)
    {
        var (elementos, total) = await _productoRepositorio.ListarAsync(filtro);

        return Ok(new ResultadoPaginadoDto<Producto>
        {
            Elementos = elementos,
            TotalRegistros = total,
            Pagina = filtro.Pagina,
            TamanioPagina = filtro.TamanioPagina
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Producto>> Obtener(int id)
    {
        var producto = await _productoRepositorio.ObtenerAsync(id);

        if (producto is null)
        {
            return NotFound(new { mensaje = "El producto no existe." });
        }

        return Ok(producto);
    }

    [HttpPost]
    public async Task<ActionResult<Producto>> Crear([FromBody] GuardarProductoDto datos)
    {
        try
        {
            var id = await _productoRepositorio.InsertarAsync(datos);
            var creado = await _productoRepositorio.ObtenerAsync(id);
            return CreatedAtAction(nameof(Obtener), new { id }, creado);
        }
        catch (ReglaNegocioException ex)
        {
            return ConvertirError(ex);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] GuardarProductoDto datos)
    {
        try
        {
            await _productoRepositorio.ActualizarAsync(id, datos);
            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return ConvertirError(ex);
        }
    }

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoDto datos)
    {
        try
        {
            await _productoRepositorio.CambiarEstadoAsync(id, datos.Estado);
            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return ConvertirError(ex);
        }
    }

    [HttpGet("categorias")]
    public async Task<ActionResult<List<Categoria>>> ListarCategorias()
    {
        return Ok(await _productoRepositorio.ListarCategoriasAsync());
    }

    [HttpGet("tamanios")]
    public async Task<ActionResult<List<Tamanio>>> ListarTamanios()
    {
        return Ok(await _productoRepositorio.ListarTamaniosAsync());
    }

    private ActionResult ConvertirError(ReglaNegocioException ex)
    {
        return ex.Codigo switch
        {
            50005 => NotFound(new { mensaje = ex.Message }),
            50004 => Conflict(new { mensaje = ex.Message }),
            _ => BadRequest(new { mensaje = ex.Message })
        };
    }
}