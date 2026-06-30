using Masayef.Api.Authorization;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.roles.view")]
[Route("api/Admin/Roles")]
public class AdminRolesController : ControllerBase
{
    private readonly IAdminPermissionService permissionService;

    public AdminRolesController(IAdminPermissionService permissionService)
    {
        this.permissionService = permissionService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
        => Ok(await permissionService.GetRolesAsync(cancellationToken));

    [AdminPermissionAuthorize("admin.roles.create")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateAdminRoleRequest request, CancellationToken cancellationToken)
        => Ok(await permissionService.CreateRoleAsync(request, cancellationToken));

    [AdminPermissionAuthorize("admin.roles.edit")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateAdminRoleRequest request, CancellationToken cancellationToken)
        => Ok(await permissionService.UpdateRoleAsync(id, request, cancellationToken));

    [AdminPermissionAuthorize("admin.roles.delete")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => Ok(await permissionService.DeleteRoleAsync(id, cancellationToken));

    [AdminPermissionAuthorize("admin.roles.managePermissions")]
    [HttpGet("{id:guid}/Permissions")]
    public async Task<IActionResult> GetPermissions(Guid id, CancellationToken cancellationToken)
        => Ok(await permissionService.GetRolePermissionsAsync(id, cancellationToken));

    [AdminPermissionAuthorize("admin.roles.managePermissions")]
    [HttpPut("{id:guid}/Permissions")]
    public async Task<IActionResult> SetPermissions(Guid id, UpdateAdminRolePermissionsRequest request, CancellationToken cancellationToken)
        => Ok(await permissionService.SetRolePermissionsAsync(id, request, cancellationToken));
}
