using Microsoft.AspNetCore.Mvc;
using P.Domain.DTO.PatternResult;
using ProyectoMaquinaIndustrial.Filters;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace ProyectoMaquinaIndustrial.Configuration;

public static class ApiConfiguration
{
    public const string FrontendCorsPolicy = "Frontend";

    public static JwtBearerEvents CreateJwtEvents() => new()
    {
        OnTokenValidated = ValidateJwtUser,
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.Headers.WWWAuthenticate = "Bearer";
            return EscribirRechazoJwtAsync(context.HttpContext, StatusCodes.Status401Unauthorized,
                "Debe iniciar sesión: el token no se envió, es inválido o está vencido.", "AUTENTICACION_REQUERIDA");
        },
        OnForbidden = context => EscribirRechazoJwtAsync(context.HttpContext, StatusCodes.Status403Forbidden,
            "Su rol no tiene permiso para realizar esta operación.", "ACCESO_DENEGADO")
    };

    private static Task EscribirRechazoJwtAsync(HttpContext context, int status, string detalle, string codigo)
    {
        context.Response.StatusCode = status;
        var result = Result<object>.Failure(status, ReasonPhrases.GetReasonPhrase(status), detalle, codigo);
        result.TraceId = context.TraceIdentifier;
        context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("Api.Autorizacion")
            .LogWarning("Autorización rechazada {Method} {Path}. Status: {Status}. TraceId: {TraceId}",
                context.Request.Method, context.Request.Path, status, result.TraceId);
        return context.Response.WriteAsJsonAsync(result, cancellationToken: context.RequestAborted);
    }

    public static IApplicationBuilder UseApiRequestStartLogging(this IApplicationBuilder app)
    {
        var logger = app.ApplicationServices.GetRequiredService<ILoggerFactory>().CreateLogger("Api");
        return app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                logger.LogInformation("Inicio {Method} {Path}. TraceId: {TraceId}",
                    context.Request.Method, context.Request.Path, context.TraceIdentifier);
            await next();
        });
    }

    private static Task ValidateJwtUser(TokenValidatedContext context)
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
