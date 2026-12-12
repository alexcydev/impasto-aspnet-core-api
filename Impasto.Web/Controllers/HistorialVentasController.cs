
using Microsoft.AspNetCore.Mvc;
using Impasto.Web.Models;
using Impasto.Web.Servicios;

namespace Impasto.Web.Controllers
{
    public class HistorialVentasController : Controller
    {
        private readonly IServicioHistorialVentas _servicio;

        public HistorialVentasController(
            IServicioHistorialVentas servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            FiltroVentasViewModel filtro)
        {
            filtro.TamanioPagina = 5;

            var modelo = new HistorialVentasIndexViewModel
            {
                Filtro = filtro
            };

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var resultado = await _servicio.ListarAsync(filtro);

            if (resultado.TotalPaginas > 0 &&
                filtro.Pagina > resultado.TotalPaginas)
            {
                filtro.Pagina = resultado.TotalPaginas;

                resultado = await _servicio.ListarAsync(filtro);
            }

            modelo.Resultado = resultado;

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(
            int id, string? returnUrl)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var venta = await _servicio.ObtenerAsync(id);

            if (venta == null)
            {
                return NotFound();
            }

            ViewBag.ReturnUrl =
                Url.IsLocalUrl(returnUrl)
                    ? returnUrl
                    : Url.Action(nameof(Index));

            return View(venta);
        }
    }
}
