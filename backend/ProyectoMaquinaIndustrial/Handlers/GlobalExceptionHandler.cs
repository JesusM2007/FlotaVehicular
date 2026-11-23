using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using P.Domain.DTO.PatternResult;
using P.Domain.Exceptions;

namespace ProyectoMaquinaIndustrial.Handlers;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        var (status, title, detail, codigo, errores) = exception switch
        {
            BadHttpRequestException badRequest => (badRequest.StatusCode, "Bad Request", badRequest.Message, "ERROR_HTTP", null),
            DbUpdateException or SqlException { Number: 547 or 2601 or 2627 } =>
                (409, "Conflict", "No se pudo guardar porque el registro entra en conflicto con datos existentes.", "CONFLICTO", null),
            ResourceNotFoundException notFound => (404, "Not Found", notFound.Message, notFound.Codigo, null),
            RolTransicionNoAutorizadoException forbidden => (403, "Forbidden", forbidden.Message, forbidden.Codigo, null),
            TransicionOrdenInvalidaException invalidTransition => (409, "Conflict", invalidTransition.Message, invalidTransition.Codigo, null),
            StockInsuficienteException stock => (409, "Conflict", stock.Message, stock.Codigo, null),
            ConflictException conflict => (409, "Conflict", conflict.Message, conflict.Codigo, null),
            BusinessValidationException validation => (400, "Bad Request", validation.Message, validation.Codigo, validation.Errores),
            BusinessException business => (400, "Bad Request", business.Message, business.Codigo, null),
            _ => (500, "Internal Server Error", "Ocurrió un error inesperado.", "ERROR_INTERNO", null)
        };

        if (status == 500)
        {
            logger.LogError(exception, "Error no controlado {TraceId} en {Method} {Path}",
                traceId, httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning(exception, "Excepción convertida en {StatusCode} {TraceId} en {Method} {Path}",
                status, traceId, httpContext.Request.Method, httpContext.Request.Path);
        }

        if (!httpContext.Response.HasStarted)
        {
            httpContext.Response.Clear();
            httpContext.Response.StatusCode = status;
            var result = Result<object>.Failure(status, title,
                $"{detail} Si el problema persiste, reporte el código {traceId}.", codigo, errores);
            result.TraceId = traceId;
            await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);
        }

        return true;
    }
}
