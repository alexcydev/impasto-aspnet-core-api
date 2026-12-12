using System.Net.Http.Headers;

namespace Impasto.Web.Servicios;

public class ManejadorToken : DelegatingHandler
{
    private readonly IHttpContextAccessor _accesor;

    public ManejadorToken(IHttpContextAccessor accesor)
    {
        _accesor = accesor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage solicitud, CancellationToken cancelacion)
    {
        var token = _accesor.HttpContext?.Session.GetString("Token");

        if (!string.IsNullOrEmpty(token))
        {
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return base.SendAsync(solicitud, cancelacion);
    }
}