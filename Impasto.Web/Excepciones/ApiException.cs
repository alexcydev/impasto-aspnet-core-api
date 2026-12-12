namespace Impasto.Web.Excepciones;

public class ApiException : Exception
{
    public ApiException(string mensaje) : base(mensaje)
    {
    }
}