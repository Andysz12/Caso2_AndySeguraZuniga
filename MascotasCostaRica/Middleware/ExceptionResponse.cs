namespace MascotasCostaRica.Middleware;

public class ExceptionResponse
{
    public bool EsCorrecto { get; set; } = false;
    public string Mensaje { get; set; } = "Ocurrió un error inesperado.";
    public int Codigo { get; set; } = 500;
}
