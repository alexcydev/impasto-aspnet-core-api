namespace Impasto.Api.Excepciones;

public class ReglaNegocioException : Exception
{
    public int Codigo { get; }

    public ReglaNegocioException(string mensaje, int codigo) : base(mensaje)
    {
        Codigo = codigo;
    }
}