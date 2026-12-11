using Impasto.Web.Excepciones;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Impasto.Web.Filtros;

public class FiltroExcepciones : IExceptionFilter
{
    private readonly ITempDataDictionaryFactory _fabricaTempData;

    public FiltroExcepciones(ITempDataDictionaryFactory fabricaTempData)
    {
        _fabricaTempData = fabricaTempData;
    }

    public void OnException(ExceptionContext contexto)
    {
        var tempData = _fabricaTempData.GetTempData(contexto.HttpContext);

        if (contexto.Exception is SesionExpiradaException sesionExpirada)
        {
            contexto.HttpContext.Session.Clear();
            tempData["Error"] = sesionExpirada.Message;
            contexto.Result = new RedirectToActionResult("Login", "Cuenta", null);
            contexto.ExceptionHandled = true;
            return;
        }

        if (contexto.Exception is ApiException apiException)
        {
            tempData["Error"] = apiException.Message;
            contexto.Result = new RedirectToActionResult("Index", "Home", null);
            contexto.ExceptionHandled = true;
        }
    }
}