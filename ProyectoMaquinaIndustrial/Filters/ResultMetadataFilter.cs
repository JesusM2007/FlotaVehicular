using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using P.Domain.DTO.PatternResult;

namespace ProyectoMaquinaIndustrial.Filters;

public sealed class ResultMetadataFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult { Value: BaseResult result })
            result.TraceId = context.HttpContext.TraceIdentifier;
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
