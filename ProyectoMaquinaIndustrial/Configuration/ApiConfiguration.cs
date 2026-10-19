using Microsoft.AspNetCore.Mvc;
using P.Domain.DTO.PatternResult;
using ProyectoMaquinaIndustrial.Filters;
using ProyectoMaquinaIndustrial.Middleware;
using Microsoft.AspNetCore.WebUtilities;

namespace ProyectoMaquinaIndustrial.Configuration;

public static class ApiConfiguration
{
    public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        return app.UseStatusCodePages(async statusContext =>
        {
            var context = statusContext.HttpContext;
            var status = context.Response.StatusCode;
            var result = Result<object>.Failure(status, ReasonPhrases.GetReasonPhrase(status),
                status == 404 ? "No se encontró la ruta solicitada." : "La solicitud no pudo completarse.",
                status == 404 ? "NO_ENCONTRADO" : "ERROR_HTTP");
            result.TraceId = context.TraceIdentifier;
            context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("Api")
                .LogWarning("Respuesta HTTP {Status}. TraceId: {TraceId}", status, result.TraceId);
            await context.Response.WriteAsJsonAsync(result, cancellationToken: context.RequestAborted);
        });
    }

    public static IMvcBuilder AddApiControllers(this IServiceCollection services) =>
        services.AddControllers(options => options.Filters.Add<ResultMetadataFilter>())
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState.Where(item => item.Value?.Errors.Count > 0)
                        .ToDictionary(item => item.Key, item => item.Value!.Errors
                            .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                                ? "El valor enviado no es válido." : error.ErrorMessage).ToArray());
                    var result = Result<object>.Failure(400, "Bad Request",
                        "Revise los campos indicados.", "VALIDACION", errors);
                    result.TraceId = context.HttpContext.TraceIdentifier;
                    return new BadRequestObjectResult(result);
                };
            });
}
