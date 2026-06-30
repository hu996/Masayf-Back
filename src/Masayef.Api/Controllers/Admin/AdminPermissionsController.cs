using Masayef.Api.Authorization;
using Masayef.Application.Common;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Route("api/Admin/Permissions")]
[Authorize(Policy = "AdminPermission:admin.users.managePermissions")]
public class AdminPermissionsController : ControllerBase
{
    private readonly IAdminPermissionService permissionService;

    public AdminPermissionsController(IAdminPermissionService permissionService)
    {
        this.permissionService = permissionService;
    }

    [HttpGet("Catalog")]
    public async Task<IActionResult> Catalog([FromQuery] string? roleName, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<AdminPermissionDto>>.Ok(await permissionService.GetPermissionCatalogAsync(roleName, cancellationToken)));

    [HttpGet("Sidebar")]
    public async Task<IActionResult> Sidebar(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<AdminSidebarGroupDto>>.Ok(await permissionService.GetSidebarGroupsAsync(User)));

    [HttpGet("Users/{userId:guid}")]
    public async Task<IActionResult> GetUserPermissions(Guid userId, CancellationToken cancellationToken)
        => Ok(await permissionService.GetUserPermissionsAsync(userId, cancellationToken));

    [HttpPut("Users/{userId:guid}")]
    public async Task<IActionResult> SetUserPermissions(Guid userId, UpdateAdminUserPermissionsRequest request, CancellationToken cancellationToken)
        => Ok(await permissionService.SetUserPermissionsAsync(userId, request, cancellationToken));
}
