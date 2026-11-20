using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using P.Domain.DTO.PatternResult;

namespace ProyectoMaquinaIndustrial.Controllers;

[ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public abstract class ApiControllerBase<TController>(ILogger<TController> logger)
    : ControllerBase, IAsyncActionFilter, IOrderedFilter
{
    // Incluye las solicitudes rechazadas por la validación automática.
    public int Order => -3000;

    [NonAction]
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var operation = context.ActionDescriptor.DisplayName;
        var ids = string.Join(", ", context.RouteData.Values
            .Where(item => item.Key.StartsWith("id", StringComparison.OrdinalIgnoreCase))
            .Select(item => $"{item.Key}={item.Value}"));
        var traceId = context.HttpContext.TraceIdentifier;
        logger.LogInformation("Inicio {Operation}. Recurso: {Ids}. TraceId: {TraceId}", operation, ids, traceId);

        var executed = await next();
        if (executed.Exception is not null && !executed.ExceptionHandled)
            return; // El middleware registra la excepción y su stack trace.

        var status = (executed.Result as IStatusCodeActionResult)?.StatusCode ?? context.HttpContext.Response.StatusCode;
        if (status >= 400)
            logger.LogWarning("Solicitud rechazada {Operation}. Recurso: {Ids}. Status: {Status}. TraceId: {TraceId}", operation, ids, status, traceId);
        else
            logger.LogInformation("Fin {Operation}. Recurso: {Ids}. Status: {Status}. TraceId: {TraceId}", operation, ids, status, traceId);
    }
}
