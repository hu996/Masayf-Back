using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Masayef.Api.Authorization;

public sealed class AdminPermissionHandler : AuthorizationHandler<AdminPermissionRequirement>
{
    private readonly IAdminPermissionService permissionService;

    public AdminPermissionHandler(IAdminPermissionService permissionService)
    {
        this.permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminPermissionRequirement requirement)
    {
        if (await permissionService.HasPermissionAsync(context.User, requirement.PermissionKey))
            context.Succeed(requirement);
    }
}
