using Impasto.Web.Filtros;
using Impasto.Web.Models;
using Impasto.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Web.Controllers;

public class CuentaController : Controller
{
    private readonly IServicioAutenticacion _servicioAutenticacion;

    public CuentaController(IServicioAutenticacion servicioAutenticacion)
    {
        _servicioAutenticacion = servicioAutenticacion;
    }

    [HttpGet]
    [SinSesion]
    public IActionResult Login()
    {
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [SinSesion]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var (respuesta, error) = await _servicioAutenticacion.IniciarSesionAsync(modelo);

        if (respuesta is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "No se pudo iniciar sesión.");
            return View(modelo);
        }

        HttpContext.Session.SetString("Token", respuesta.Token);
        HttpContext.Session.SetString("ExpiraEn", respuesta.ExpiraEn.ToString("O"));
        HttpContext.Session.SetString("NombreUsuario", respuesta.NombreUsuario);
        HttpContext.Session.SetString("NombreCompleto", respuesta.NombreCompleto);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Salir()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}