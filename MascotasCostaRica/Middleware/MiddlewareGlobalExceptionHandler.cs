using System.Net;
using System.Text.Json;

namespace MascotasCostaRica.Middleware;

public class MiddlewareGlobalExceptionHandler
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MiddlewareGlobalExceptionHandler> _logger;

    public MiddlewareGlobalExceptionHandler(
        RequestDelegate next,
        ILogger<MiddlewareGlobalExceptionHandler> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado durante la solicitud.");
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var respuesta = new ExceptionResponse
            {
                EsCorrecto = false,
                Mensaje = "Ocurrió un error interno. Revise los registros de la aplicación.",
                Codigo = 500
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(respuesta));
        }
    }
}
