using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Impasto.Web.Filtros;

public class FiltroSesion : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext contexto)
    {
        var permiteSinSesion = contexto.ActionDescriptor.EndpointMetadata
            .OfType<SinSesionAttribute>()
            .Any();

        if (permiteSinSesion)
        {
            return;
        }

        var sesion = contexto.HttpContext.Session;
        var token = sesion.GetString("Token");
        var expiraTexto = sesion.GetString("ExpiraEn");

        var vigente = !string.IsNullOrEmpty(token)
            && DateTime.TryParse(expiraTexto, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var expiraEn)
            && expiraEn > DateTime.UtcNow;

        if (!vigente)
        {
            sesion.Clear();
            contexto.Result = new RedirectToActionResult("Login", "Cuenta", null);
        }
    }

    public void OnActionExecuted(ActionExecutedContext contexto)
    {
    }
}