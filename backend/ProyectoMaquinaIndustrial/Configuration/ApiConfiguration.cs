using Microsoft.AspNetCore.Mvc;
using P.Domain.DTO.PatternResult;
using ProyectoMaquinaIndustrial.Filters;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProyectoMaquinaIndustrial.Realtime;

namespace ProyectoMaquinaIndustrial.Configuration;

public static class ApiConfiguration
{
    public const string FrontendCorsPolicy = "Frontend";
    public const string StockHubCorsPolicy = "StockHubFrontend";

    public static Task LeerTokenStockHub(MessageReceivedContext context)
    {
        if (context.Request.Path == StockHub.Ruta
            && (context.HttpContext.WebSockets.IsWebSocketRequest
                || context.Request.Headers.Accept.ToString().Contains("text/event-stream", StringComparison.OrdinalIgnoreCase))
            && context.Request.Query.TryGetValue("access_token", out var token))
            context.Token = token.ToString();
        return Task.CompletedTask;
    }

    public static Task ValidateJwtUser(TokenValidatedContext context)
    {
        if (!int.TryParse(context.Principal?.FindFirst("sub")?.Value, out var idUsuario) || idUsuario <= 0)
            context.Fail("El token no identifica al usuario.");
        return Task.CompletedTask;
    }

    public static IServiceCollection AddApiCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(StockHubCorsPolicy, policy => policy.WithOrigins(allowedOrigins)
                .WithMethods("GET", "POST", "DELETE").AllowAnyHeader());
            options.AddPolicy(FrontendCorsPolicy, policy => policy
            .WithOrigins(allowedOrigins)
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .WithHeaders("Content-Type", "Authorization")
            .WithExposedHeaders("Location")
            .SetPreflightMaxAge(TimeSpan.FromMinutes(10)));
        });

        return services;
    }

    public static IApplicationBuilder UseApiSecurityHeaders(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["X-Frame-Options"] = "DENY";
                headers["Referrer-Policy"] = "no-referrer";
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

                // Scalar necesita scripts y estilos; el resto de la API solo entrega JSON e imágenes.
                if (!context.Request.Path.StartsWithSegments("/scalar"))
                    headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";

                return Task.CompletedTask;
            });

            await next();
        });
    }

    public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app)
    {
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
