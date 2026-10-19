using System.Net.Mime;
using System.Text.Json;

namespace ProyectoMaquinaIndustrial.Middleware;

/// <summary>
/// Middleware UNICO de manejo global de excepciones.
///
/// Los casos de negocio (400 / 404 / 409) los traduce la capa Application y
/// salen por Result&lt;T&gt;. Este middleware es la red de seguridad: captura
/// cualquier excepcion NO controlada, la registra con su stack trace y responde
/// 500 con el mismo formato de error de la API, incluyendo el traceId para
/// poder correlacionar la peticion con la entrada del log.
///
/// Nunca se loguean datos sensibles (contrasenas, tokens) ni objetos completos:
/// solo el tipo de excepcion, el mensaje, el traceId y el stack.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var traceId = context.TraceIdentifier;

        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente corto la peticion: no es un error del servidor, no se registra como tal.
            _logger.LogInformation("Peticion cancelada por el cliente. TraceId: {TraceId}", traceId);
        }
        catch (Exception exception)
        {
            // Se registra ANTES de responder, como exige el enunciado.
            _logger.LogError(
                exception,
                "Error no controlado al procesar {Method} {Path}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path.Value,
                traceId);

            await WriteErrorAsync(context, traceId);
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, string traceId)
    {
        // Si la respuesta ya empezo a escribirse no se puede cambiar el codigo:
        // se corta la conexion y el log ya quedo registrado.
        if (context.Response.HasStarted)
        {
            context.Abort();
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = MediaTypeNames.Application.Json;

        var payload = new ApiErrorResponse
        {
            Codigo = "ERROR_INTERNO",
            Status = StatusCodes.Status500InternalServerError,
            Mensaje = "Ocurrio un error inesperado al procesar la solicitud.",
            Timestamp = DateTime.UtcNow,
            TraceId = traceId
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
