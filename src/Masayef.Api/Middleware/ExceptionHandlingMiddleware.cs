using FluentValidation;
using Google.Apis.Auth;
using Masayef.Application.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Masayef.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<ExceptionHandlingMiddleware> logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = exception switch
        {
            ValidationException validationException => ApiResponse<object>.Fail(
                "بيانات الطلب غير صحيحة",
                validationException.Errors.Select(x => x.ErrorMessage).ToList(),
                StatusCodes.Status400BadRequest),

            UnauthorizedAccessException => ApiResponse<object>.Fail(
                "غير مصرح بتنفيذ هذه العملية",
                statusCode: StatusCodes.Status401Unauthorized),

            InvalidJwtException or SecurityTokenException => ApiResponse<object>.Fail(
                "تعذر التحقق من بيانات الدخول.",
                statusCode: StatusCodes.Status401Unauthorized),

            KeyNotFoundException => ApiResponse<object>.Fail(
                "العنصر المطلوب غير موجود",
                statusCode: StatusCodes.Status404NotFound),

            DbUpdateException => ApiResponse<object>.Fail(
                "حدث خطأ أثناء حفظ البيانات",
                statusCode: StatusCodes.Status409Conflict),

            _ => ApiResponse<object>.Fail(
                "حدث خطأ غير متوقع، برجاء المحاولة لاحقاً",
                statusCode: StatusCodes.Status500InternalServerError)
        };

        if (response.StatusCode >= 500)
            logger.LogError(exception, "Unhandled request error {Method} {Path}", context.Request.Method, context.Request.Path);
        else
            logger.LogWarning(exception, "Request failed {Method} {Path}", context.Request.Method, context.Request.Path);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}
