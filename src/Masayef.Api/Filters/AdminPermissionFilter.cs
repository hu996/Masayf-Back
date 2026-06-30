using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Masayef.Api.Filters;

public sealed class AdminPermissionFilter : IAsyncAuthorizationFilter
{
    private readonly IAdminPermissionService permissionService;

    public AdminPermissionFilter(IAdminPermissionService permissionService)
    {
        this.permissionService = permissionService;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return;

        var descriptor = context.ActionDescriptor as ControllerActionDescriptor;
        if (descriptor is null)
            return;

        var controller = descriptor.ControllerName;
        if (!controller.StartsWith("Admin", StringComparison.OrdinalIgnoreCase))
            return;

        var permission = await permissionService.GetPermissionCatalogAsync(cancellationToken: context.HttpContext.RequestAborted);
        var mapped = permission.FirstOrDefault(x =>
            x.Controller == controller &&
            x.Action == descriptor.ActionName &&
            x.IsActive);

        if (mapped is null)
            return;

        if (context.HttpContext.User?.Identity?.IsAuthenticated != true)
        {
            context.Result = new ChallengeResult();
            return;
        }

        if (!await permissionService.HasPermissionAsync(context.HttpContext.User, mapped.Code))
            context.Result = new ForbidResult();
    }
}
