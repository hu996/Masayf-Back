using FluentValidation;
using Masayef.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Masayef.Api.Filters;

public class FluentValidationFilter : IAsyncActionFilter
{
    private readonly IServiceProvider serviceProvider;

    public FluentValidationFilter(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new List<string>();

        foreach (var argument in context.ActionArguments.Values.Where(x => x is not null))
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(argument!.GetType());
            if (serviceProvider.GetService(validatorType) is not IValidator validator)
                continue;

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);
            if (!result.IsValid)
                errors.AddRange(result.Errors.Select(x => x.ErrorMessage));
        }

        if (errors.Count > 0)
        {
            var response = ApiResponse<object>.Fail("بيانات الطلب غير صحيحة", errors, StatusCodes.Status400BadRequest);
            context.Result = new BadRequestObjectResult(response);
            return;
        }

        await next();
    }
}
