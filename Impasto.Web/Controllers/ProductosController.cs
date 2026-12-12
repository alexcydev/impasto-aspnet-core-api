using Impasto.Web.Models;
using Impasto.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Impasto.Web.Controllers;

public class ProductosController : Controller
{
    private readonly IServicioProductos _servicioProductos;

    public ProductosController(IServicioProductos servicioProductos)
    {
        _servicioProductos = servicioProductos;
    }

    [HttpGet]
    public async Task<IActionResult> Index(FiltroProductosViewModel filtro)
    {
        if (filtro.Pagina < 1)
        {
            filtro.Pagina = 1;
        }

        filtro.TamanioPagina = 5;

        var resultado = await _servicioProductos.ListarAsync(filtro);

        if (resultado.Elementos.Count == 0 && resultado.TotalRegistros > 0 && filtro.Pagina > 1)
        {
            filtro.Pagina = Math.Max(1, resultado.TotalPaginas);
            resultado = await _servicioProductos.ListarAsync(filtro);
        }

        var modelo = new ProductosIndexViewModel
        {
            Filtro = filtro,
            Resultado = resultado,
            Categorias = await _servicioProductos.ListarCategoriasAsync()
        };

        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        var modelo = new ProductoFormViewModel();
        await CargarListasAsync(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ProductoFormViewModel modelo)
    {
        if (ModelState.IsValid)
        {
            var resultado = await _servicioProductos.CrearAsync(modelo);

            if (resultado.Exito)
            {
                TempData["Exito"] = "Producto registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No se pudo registrar el producto.");
        }

        await CargarListasAsync(modelo);
        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var producto = await _servicioProductos.ObtenerAsync(id);

        if (producto is null)
        {
            TempData["Error"] = "El producto no existe.";
            return RedirectToAction(nameof(Index));
        }

        var modelo = new ProductoFormViewModel
        {
            IdProducto = producto.IdProducto,
            IdCategoria = producto.IdCategoria,
            IdTamanio = producto.IdTamanio,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Stock = producto.Stock,
            Estado = producto.Estado
        };

        await CargarListasAsync(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ProductoFormViewModel modelo)
    {
        if (ModelState.IsValid)
        {
            var resultado = await _servicioProductos.ActualizarAsync(modelo);

            if (resultado.Exito)
            {
                TempData["Exito"] = "Producto actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No se pudo actualizar el producto.");
        }

        await CargarListasAsync(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool estado, string? returnUrl)
    {
        var resultado = await _servicioProductos.CambiarEstadoAsync(id, estado);

        if (resultado.Exito)
        {
            TempData["Exito"] = estado ? "Producto activado." : "Producto desactivado.";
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

    private async Task CargarListasAsync(ProductoFormViewModel modelo)
    {
        modelo.Categorias = await _servicioProductos.ListarCategoriasAsync();
        modelo.Tamanios = await _servicioProductos.ListarTamaniosAsync();
    }
}