namespace Impasto.Web.Excepciones;

public class SesionExpiradaException : Exception
{
    public SesionExpiradaException() : base("Su sesión expiró. Ingrese nuevamente.")
    {
    }
}