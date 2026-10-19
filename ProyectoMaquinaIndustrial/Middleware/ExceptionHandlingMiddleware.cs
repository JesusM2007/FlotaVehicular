using P.Domain.DTO.PatternResult;
using P.Domain.Exceptions;

namespace ProyectoMaquinaIndustrial.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("Petición cancelada por el cliente. TraceId: {TraceId}", context.TraceIdentifier);
        }
        catch (BusinessException exception)
        {
            var status = exception switch
            {
                ResourceNotFoundException => 404,
                ConflictException => 409,
                _ => 400
            };
            logger.LogWarning(exception, "Error de negocio {Codigo}. Status: {Status}. TraceId: {TraceId}",
                exception.Codigo, status, context.TraceIdentifier);
            var title = status switch { 404 => "Not Found", 409 => "Conflict", _ => "Bad Request" };
            await WriteErrorAsync(context, Result<object>.Failure(status, title, exception.Message,
                exception.Codigo, (exception as BusinessValidationException)?.Errores));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Error no controlado en {Method}. TraceId: {TraceId}",
                context.Request.Method, context.TraceIdentifier);
            await WriteErrorAsync(context, Result<object>.Failure(500, "Internal Server Error",
                "Ocurrió un error inesperado al procesar la solicitud.", "ERROR_INTERNO"));
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, Result<object> result)
    {
        if (context.Response.HasStarted)
        {
            context.Abort();
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = result.Status;
        result.TraceId = context.TraceIdentifier;
        await context.Response.WriteAsJsonAsync(result, cancellationToken: context.RequestAborted);
    }
}
