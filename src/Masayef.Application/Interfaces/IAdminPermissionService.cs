using Masayef.Application.Common;
using Masayef.Application.DTOs.Admin;
using System.Security.Claims;

namespace Masayef.Application.Interfaces;

public interface IAdminPermissionService
{
    Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permissionCode);
    Task<IReadOnlyList<AdminSidebarGroupDto>> GetSidebarGroupsAsync(ClaimsPrincipal user);
    Task<IReadOnlyList<Guid>> GetRolePermissionIdsAsync(string roleName);
    Task<IReadOnlyList<AdminPermissionDto>> GetPermissionCatalogAsync(string? roleName = null, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<AdminRoleDto>>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse<AdminRoleDto>> CreateRoleAsync(CreateAdminRoleRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<AdminRoleDto>> UpdateRoleAsync(Guid roleId, UpdateAdminRoleRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken = default);
    Task<ApiResponse<IReadOnlyList<AdminPermissionDto>>> GetRolePermissionsAsync(Guid roleId, CancellationToken cancellationToken = default);
    Task<ApiResponse<IReadOnlyList<AdminPermissionDto>>> SetRolePermissionsAsync(Guid roleId, UpdateAdminRolePermissionsRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<AdminUserPermissionDto>>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<AdminUserPermissionDto>>> SetUserPermissionsAsync(Guid userId, UpdateAdminUserPermissionsRequest request, CancellationToken cancellationToken = default);
    Task<bool> HasPermissionAsync(Guid userId, string permissionKey, CancellationToken cancellationToken = default);
    Task<bool> HasAnyAccessAsync(Guid userId, CancellationToken cancellationToken = default);
}
