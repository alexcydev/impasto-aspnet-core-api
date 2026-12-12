using Impasto.Web.Models;
using Impasto.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Web.Controllers;

public class PromocionesController : Controller
{
    private readonly IServicioPromociones _servicioPromociones;

    public PromocionesController(IServicioPromociones servicioPromociones)
    {
        _servicioPromociones = servicioPromociones;
    }

    [HttpGet]
    public async Task<IActionResult> Index(FiltroPromocionesViewModel filtro)
    {
        if (filtro.Pagina < 1)
        {
            filtro.Pagina = 1;
        }

        filtro.TamanioPagina = 5;

        var resultado = await _servicioPromociones.ListarAsync(filtro);

        if (resultado.Elementos.Count == 0 && resultado.TotalRegistros > 0 && filtro.Pagina > 1)
        {
            filtro.Pagina = Math.Max(1, resultado.TotalPaginas);
            resultado = await _servicioPromociones.ListarAsync(filtro);
        }

        return View(new PromocionesIndexViewModel
        {
            Filtro = filtro,
            Resultado = resultado
        });
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var promocion = await _servicioPromociones.ObtenerAsync(id);

        if (promocion is null)
        {
            TempData["Error"] = "La promoción no existe.";
            return RedirectToAction(nameof(Index));
        }

        return View(promocion);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool estado, string? returnUrl)
    {
        var resultado = await _servicioPromociones.CambiarEstadoAsync(id, estado);

        if (resultado.Exito)
        {
            TempData["Exito"] = estado ? "Promoción activada." : "Promoción desactivada.";
        }
        else
        {
            TempData["Error"] = resultado.Mensaje ?? "No se pudo cambiar el estado.";
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }
}