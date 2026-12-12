using System.Text.RegularExpressions;
using Impasto.Web.Excepciones;
using Impasto.Web.Models;
using Impasto.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Web.Controllers;

public class VentasController : Controller
{
    private readonly IServicioVentas _servicioVentas;

    public VentasController(IServicioVentas servicioVentas)
    {
        _servicioVentas = servicioVentas;
    }

    [HttpGet]
    public async Task<IActionResult> Nueva()
    {
        var productos = await _servicioVentas.ListarProductosAsync();
        return View(productos);
    }

    [HttpGet]
    public async Task<IActionResult> BuscarCliente(string dni)
    {
        if (string.IsNullOrWhiteSpace(dni) || !Regex.IsMatch(dni, @"^\d{8}$"))
        {
            return Json(new { exito = false, mensaje = "El DNI debe tener 8 dígitos." });
        }

        try
        {
            var cliente = await _servicioVentas.BuscarClienteAsync(dni);

            if (cliente is null)
            {
                return Json(new { exito = true, encontrado = false });
            }

            return Json(new
            {
                exito = true,
                encontrado = true,
                nombres = cliente.Nombres,
                apellidos = cliente.Apellidos
            });
        }
        catch (SesionExpiradaException)
        {
            return StatusCode(401, new { exito = false, mensaje = "Su sesión expiró. Ingrese nuevamente." });
        }
        catch (ApiException ex)
        {
            return Json(new { exito = false, mensaje = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar([FromBody] RegistrarVentaRequest solicitud)
    {
        try
        {
            var (resultado, error) = await _servicioVentas.RegistrarAsync(solicitud);

            if (resultado is null)
            {
                return Json(new { exito = false, mensaje = error ?? "La venta no pudo registrarse." });
            }

            return Json(new
            {
                exito = true,
                idVenta = resultado.IdVenta,
                numeroBoleta = resultado.NumeroBoleta,
                total = resultado.Total,
                vuelto = resultado.Vuelto
            });
        }
        catch (SesionExpiradaException)
        {
            return StatusCode(401, new { exito = false, mensaje = "Su sesión expiró. Ingrese nuevamente." });
        }
        catch (ApiException ex)
        {
            return Json(new { exito = false, mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Boleta(int id)
    {
        var boleta = await _servicioVentas.ObtenerBoletaAsync(id);

        if (boleta is null)
        {
            TempData["Error"] = "La boleta no existe.";
            return RedirectToAction(nameof(Nueva));
        }

        return View(boleta);
    }
}
