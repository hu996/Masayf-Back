using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Masayef.Api.Filters;

public class ApiResponseStatusCodeFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult objectResult || objectResult.Value is null)
            return;

        var statusCodeProperty = objectResult.Value.GetType().GetProperty("StatusCode", BindingFlags.Public | BindingFlags.Instance);
        if (statusCodeProperty?.GetValue(objectResult.Value) is int statusCode)
        {
            objectResult.StatusCode = statusCode;
        }
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
