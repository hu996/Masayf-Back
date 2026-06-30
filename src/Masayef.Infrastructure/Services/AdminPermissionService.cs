using System.Security.Claims;
using Masayef.Application.Common;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public class AdminPermissionService : IAdminPermissionService
{
    private const string AdminRoleName = "Admin";
    private const string AdminEmail = "admin@masayef.local";
    private const string PermissionClaimType = ClaimTypes.Role;

    private readonly IApplicationDbContext db;
    private readonly RoleManager<IdentityRole<Guid>> roleManager;
    private readonly UserManager<ApplicationUser> userManager;

    public AdminPermissionService(
        IApplicationDbContext db,
        RoleManager<IdentityRole<Guid>> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        this.db = db;
        this.roleManager = roleManager;
        this.userManager = userManager;
    }

    public async Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permissionCode)
    {
        if (user?.Identity?.IsAuthenticated != true || string.IsNullOrWhiteSpace(permissionCode))
            return false;

        if (await IsSuperAdminAsync(user))
            return true;

        var roleNames = GetRoleNames(user);
        var permission = await db.SystemPermissions
            .AsNoTracking()
            .Where(x => x.Code == permissionCode && x.IsActive)
            .Select(x => new { x.Id, x.Code })
            .FirstOrDefaultAsync();

        if (permission is null)
            return false;

        if (await HasRolePermissionAsync(roleNames, permission.Id))
            return true;

        return false;
    }

    public async Task<IReadOnlyList<AdminSidebarGroupDto>> GetSidebarGroupsAsync(ClaimsPrincipal user)
    {
        if (user?.Identity?.IsAuthenticated != true)
            return Array.Empty<AdminSidebarGroupDto>();

        if (await IsSuperAdminAsync(user))
        {
            var allMenuItems = await db.SystemPermissions
                .AsNoTracking()
                .Where(x => x.IsActive && x.IsMenuItem)
                .OrderBy(x => x.MenuGroup)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.NameAr)
                .ToListAsync();

            return allMenuItems
                .GroupBy(x => string.IsNullOrWhiteSpace(x.MenuGroup) ? "General" : x.MenuGroup!)
                .Select(group => new AdminSidebarGroupDto(
                    group.Key,
                    group.Select(x => new AdminSidebarItemDto(x.Id, x.Code, x.NameAr, x.NameEn, x.Controller, x.Action, x.SortOrder))
                        .ToList()))
                .ToList();
        }

        var roleNames = GetRoleNames(user);
        var permissions = await GetVisiblePermissionsAsync(roleNames);

        return permissions
            .Where(x => x.IsMenuItem && x.IsActive)
            .GroupBy(x => string.IsNullOrWhiteSpace(x.MenuGroup) ? "General" : x.MenuGroup!)
            .OrderBy(x => x.Key)
            .Select(group => new AdminSidebarGroupDto(
                group.Key,
                group.OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.NameAr)
                    .Select(x => new AdminSidebarItemDto(x.Id, x.Code, x.NameAr, x.NameEn, x.Controller, x.Action, x.SortOrder))
                    .ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<Guid>> GetRolePermissionIdsAsync(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return Array.Empty<Guid>();

        if (string.Equals(roleName.Trim(), AdminRoleName, StringComparison.OrdinalIgnoreCase))
        {
            return await db.SystemPermissions
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.SortOrder)
                .Select(x => x.Id)
                .ToListAsync();
        }

        return await db.RolePermissions
            .AsNoTracking()
            .Where(x => x.RoleName == roleName.Trim())
            .Select(x => x.SystemPermissionId)
            .Distinct()
            .ToListAsync();
    }

    public async Task<IReadOnlyList<AdminPermissionDto>> GetPermissionCatalogAsync(string? roleName = null, CancellationToken cancellationToken = default)
    {
        var assignedIds = roleName is null
            ? Array.Empty<Guid>()
            : await GetRolePermissionIdsAsync(roleName);

        return await db.SystemPermissions
            .AsNoTracking()
            .OrderBy(x => x.MenuGroup)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.NameAr)
            .Select(x => new AdminPermissionDto(
                x.Id,
                x.Code,
                x.NameAr,
                x.NameEn,
                x.Controller,
                x.Action,
                x.MenuGroup,
                x.SortOrder,
                x.IsMenuItem,
                x.IsActive,
                assignedIds.Contains(x.Id)))
            .ToListAsync(cancellationToken);
    }

    public async Task<ApiResponse<List<AdminRoleDto>>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await roleManager.Roles
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        var items = new List<AdminRoleDto>();
        foreach (var role in roles)
        {
            var permissionKeys = await GetRolePermissionCodesAsync(role.Name ?? string.Empty, cancellationToken);
            var usersCount = await userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
            items.Add(new AdminRoleDto(role.Id, role.Name ?? string.Empty, permissionKeys, usersCount.Count));
        }

        return ApiResponse<List<AdminRoleDto>>.Ok(items);
    }

    public async Task<ApiResponse<AdminRoleDto>> CreateRoleAsync(CreateAdminRoleRequest request, CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return ApiResponse<AdminRoleDto>.Fail("اسم النوع مطلوب", statusCode: 400);

        if (await roleManager.RoleExistsAsync(name))
            return ApiResponse<AdminRoleDto>.Fail("النوع موجود بالفعل", statusCode: 409);

        var role = new IdentityRole<Guid>(name);
        var createResult = await roleManager.CreateAsync(role);
        if (!createResult.Succeeded)
            return ApiResponse<AdminRoleDto>.Fail("فشل إنشاء النوع", createResult.Errors.Select(x => x.Description).ToList());

        var permissionResult = await SetRolePermissionsInternalAsync(role, request.PermissionKeys, cancellationToken);
        if (!permissionResult.Success)
            return ApiResponse<AdminRoleDto>.Fail(permissionResult.Message, permissionResult.Errors, permissionResult.StatusCode);

        return await GetRoleDtoAsync(role, cancellationToken);
    }

    public async Task<ApiResponse<AdminRoleDto>> UpdateRoleAsync(Guid roleId, UpdateAdminRoleRequest request, CancellationToken cancellationToken = default)
    {
        var role = await roleManager.FindByIdAsync(roleId.ToString());
        if (role is null)
            return ApiResponse<AdminRoleDto>.Fail("النوع غير موجود", statusCode: 404);

        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return ApiResponse<AdminRoleDto>.Fail("اسم النوع مطلوب", statusCode: 400);

        var duplicate = await roleManager.Roles.AnyAsync(x => x.Id != roleId && x.NormalizedName == name.ToUpperInvariant(), cancellationToken);
        if (duplicate)
            return ApiResponse<AdminRoleDto>.Fail("يوجد نوع آخر بنفس الاسم", statusCode: 409);

        role.Name = name;
        role.NormalizedName = name.ToUpperInvariant();
        var updateResult = await roleManager.UpdateAsync(role);
        if (!updateResult.Succeeded)
            return ApiResponse<AdminRoleDto>.Fail("فشل تحديث النوع", updateResult.Errors.Select(x => x.Description).ToList());

        var permissionResult = await SetRolePermissionsInternalAsync(role, request.PermissionKeys, cancellationToken);
        if (!permissionResult.Success)
            return ApiResponse<AdminRoleDto>.Fail(permissionResult.Message, permissionResult.Errors, permissionResult.StatusCode);

        return await GetRoleDtoAsync(role, cancellationToken);
    }

    public async Task<ApiResponse<bool>> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await roleManager.FindByIdAsync(roleId.ToString());
        if (role is null)
            return ApiResponse<bool>.Fail("النوع غير موجود", statusCode: 404);

        if (string.Equals(role.Name, AdminRoleName, StringComparison.OrdinalIgnoreCase))
            return ApiResponse<bool>.Fail("لا يمكن حذف نوع Admin", statusCode: 409);

        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
        if (usersInRole.Count > 0)
            return ApiResponse<bool>.Fail("لا يمكن حذف نوع يحتوي على مستخدمين", statusCode: 409);

        await DeleteRolePermissionsAsync(role.Name ?? string.Empty, cancellationToken);

        var deleteResult = await roleManager.DeleteAsync(role);
        if (!deleteResult.Succeeded)
            return ApiResponse<bool>.Fail("فشل حذف النوع", deleteResult.Errors.Select(x => x.Description).ToList());

        return ApiResponse<bool>.Ok(true, "تم حذف النوع");
    }

    public async Task<ApiResponse<IReadOnlyList<AdminPermissionDto>>> GetRolePermissionsAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await roleManager.FindByIdAsync(roleId.ToString());
        if (role is null)
            return ApiResponse<IReadOnlyList<AdminPermissionDto>>.Fail("النوع غير موجود", statusCode: 404);

        var permissions = await GetPermissionCatalogAsync(role.Name, cancellationToken);
        return ApiResponse<IReadOnlyList<AdminPermissionDto>>.Ok(permissions);
    }

    public async Task<ApiResponse<IReadOnlyList<AdminPermissionDto>>> SetRolePermissionsAsync(Guid roleId, UpdateAdminRolePermissionsRequest request, CancellationToken cancellationToken = default)
    {
        var role = await roleManager.FindByIdAsync(roleId.ToString());
        if (role is null)
            return ApiResponse<IReadOnlyList<AdminPermissionDto>>.Fail("النوع غير موجود", statusCode: 404);

        var permissionResult = await SetRolePermissionsInternalByIdsAsync(role.Name ?? string.Empty, request.PermissionIds, cancellationToken);
        if (!permissionResult.Success)
            return ApiResponse<IReadOnlyList<AdminPermissionDto>>.Fail(permissionResult.Message, permissionResult.Errors, permissionResult.StatusCode);

        return await GetRolePermissionsAsync(roleId, cancellationToken);
    }

    public async Task<ApiResponse<List<AdminUserPermissionDto>>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (user is null)
            return ApiResponse<List<AdminUserPermissionDto>>.Fail("المستخدم غير موجود", statusCode: 404);

        var roles = (await userManager.GetRolesAsync(user)).ToList();
        var isAdmin = roles.Any(x => string.Equals(x, AdminRoleName, StringComparison.OrdinalIgnoreCase));
        var permissionIds = isAdmin
            ? await GetRolePermissionIdsAsync(AdminRoleName)
            : Array.Empty<Guid>();
        if (permissionIds.Count == 0 && roles.Count > 0)
        {
            permissionIds = await db.RolePermissions
                .AsNoTracking()
                .Where(x => roles.Contains(x.RoleName))
                .Select(x => x.SystemPermissionId)
                .Distinct()
                .ToListAsync(cancellationToken);
        }

        var permissions = await db.SystemPermissions
            .AsNoTracking()
            .Where(x => permissionIds.Contains(x.Id))
            .OrderBy(x => x.Code)
            .Select(x => new AdminUserPermissionDto(
                user.Id,
                user.UserName ?? string.Empty,
                user.FullName,
                x.Code,
                true,
                user.CreatedAt,
                user.CreatedAt))
            .ToListAsync(cancellationToken);

        return ApiResponse<List<AdminUserPermissionDto>>.Ok(permissions);
    }

    public async Task<ApiResponse<List<AdminUserPermissionDto>>> SetUserPermissionsAsync(Guid userId, UpdateAdminUserPermissionsRequest request, CancellationToken cancellationToken = default)
    {
        return ApiResponse<List<AdminUserPermissionDto>>.Fail(
            "إدارة الصلاحيات هنا أصبحت مبنية على الأدوار فقط. استخدم شاشة Roles لتعديل الصلاحيات.",
            statusCode: 400);
    }

    public async Task<bool> HasPermissionAsync(Guid userId, string permissionKey, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty || string.IsNullOrWhiteSpace(permissionKey))
            return false;

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
            return false;

        var roleNames = await userManager.GetRolesAsync(user);
        if (roleNames.Any(x => string.Equals(x, AdminRoleName, StringComparison.OrdinalIgnoreCase)))
            return true;

        var permission = await db.SystemPermissions
            .AsNoTracking()
            .Where(x => x.Code == permissionKey && x.IsActive)
            .Select(x => new { x.Id, x.Code })
            .FirstOrDefaultAsync(cancellationToken);

        if (permission is not null && await HasRolePermissionAsync(roleNames, permission.Id))
            return true;

        return false;
    }

    public async Task<bool> HasAnyAccessAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return false;

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
            return false;

        var roles = (await userManager.GetRolesAsync(user)).ToList();
        if (roles.Any(x => string.Equals(x, AdminRoleName, StringComparison.OrdinalIgnoreCase)))
            return true;

        foreach (var roleName in roles)
        {
            if ((await GetRolePermissionIdsAsync(roleName)).Count > 0)
                return true;
        }

        return false;
    }

    private async Task<bool> HasRolePermissionAsync(IEnumerable<string> roleNames, Guid permissionId)
    {
        var normalized = NormalizeStrings(roleNames);
        if (normalized.Count == 0)
            return false;

        return await db.RolePermissions.AnyAsync(x => normalized.Contains(x.RoleName) && x.SystemPermissionId == permissionId);
    }

    private async Task<IReadOnlyList<SystemPermission>> GetVisiblePermissionsAsync(IEnumerable<string> roleNames)
    {
        var normalized = NormalizeStrings(roleNames);
        if (normalized.Any(x => string.Equals(x, AdminRoleName, StringComparison.OrdinalIgnoreCase)))
        {
            return await db.SystemPermissions
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        var ids = await db.RolePermissions
            .AsNoTracking()
            .Where(x => normalized.Contains(x.RoleName))
            .Select(x => x.SystemPermissionId)
            .Distinct()
            .ToListAsync();

        if (ids.Count == 0)
            return Array.Empty<SystemPermission>();

        return await db.SystemPermissions
            .AsNoTracking()
            .Where(x => x.IsActive && ids.Contains(x.Id))
            .ToListAsync();
    }

    private async Task<ApiResponse<AdminRoleDto>> GetRoleDtoAsync(IdentityRole<Guid> role, CancellationToken cancellationToken)
    {
        var permissionKeys = await GetRolePermissionCodesAsync(role.Name ?? string.Empty, cancellationToken);
        var usersCount = await userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
        return ApiResponse<AdminRoleDto>.Ok(new AdminRoleDto(role.Id, role.Name ?? string.Empty, permissionKeys, usersCount.Count));
    }

    private async Task<List<string>> GetRolePermissionCodesAsync(string roleName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return [];

        if (string.Equals(roleName, AdminRoleName, StringComparison.OrdinalIgnoreCase))
        {
            return await db.SystemPermissions
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Code)
                .Select(x => x.Code)
                .ToListAsync(cancellationToken);
        }

        return await db.RolePermissions
            .AsNoTracking()
            .Where(x => x.RoleName == roleName)
            .Join(db.SystemPermissions.AsNoTracking(), rp => rp.SystemPermissionId, sp => sp.Id, (rp, sp) => sp.Code)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);
    }

    private async Task<ApiResponse<List<string>>> SetRolePermissionsInternalAsync(IdentityRole<Guid> role, IReadOnlyList<string>? permissionKeys, CancellationToken cancellationToken)
    {
        var keys = NormalizeStrings(permissionKeys);
        var permissions = await db.SystemPermissions
            .Where(x => keys.Contains(x.Code) && x.IsActive)
            .ToListAsync(cancellationToken);

        var unknownKeys = keys.Except(permissions.Select(x => x.Code), StringComparer.OrdinalIgnoreCase).ToList();
        if (unknownKeys.Count > 0)
            return ApiResponse<List<string>>.Fail($"صلاحيات غير معروفة: {string.Join(", ", unknownKeys)}", statusCode: 400);

        await DeleteRolePermissionsAsync(role.Name ?? string.Empty, cancellationToken);

        foreach (var permission in permissions)
        {
            db.RolePermissions.Add(new RolePermission
            {
                RoleName = role.Name ?? string.Empty,
                SystemPermissionId = permission.Id
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<List<string>>.Ok(keys, "تم تحديث صلاحيات النوع");
    }

    private async Task<ApiResponse<List<Guid>>> SetRolePermissionsInternalByIdsAsync(string roleName, IReadOnlyList<Guid> permissionIds, CancellationToken cancellationToken)
    {
        var ids = permissionIds.Distinct().ToList();
        var permissions = await db.SystemPermissions
            .Where(x => ids.Contains(x.Id) && x.IsActive)
            .ToListAsync(cancellationToken);

        var unknownIds = ids.Except(permissions.Select(x => x.Id)).ToList();
        if (unknownIds.Count > 0)
            return ApiResponse<List<Guid>>.Fail($"صلاحيات غير معروفة: {string.Join(", ", unknownIds)}", statusCode: 400);

        await DeleteRolePermissionsAsync(roleName, cancellationToken);

        foreach (var permission in permissions)
        {
            db.RolePermissions.Add(new RolePermission
            {
                RoleName = roleName,
                SystemPermissionId = permission.Id
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<List<Guid>>.Ok(ids, "تم تحديث صلاحيات النوع");
    }

    private async Task DeleteRolePermissionsAsync(string roleName, CancellationToken cancellationToken)
    {
        var existing = await db.RolePermissions
            .Where(x => x.RoleName == roleName)
            .ToListAsync(cancellationToken);

        if (existing.Count > 0)
            db.RolePermissions.RemoveRange(existing);
    }

    private List<string> GetRoleNames(ClaimsPrincipal user)
    {
        return user.Claims
            .Where(x => x.Type == PermissionClaimType || x.Type == ClaimTypes.Role)
            .Select(x => x.Value.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool IsSuperAdmin(ApplicationUser user)
    {
        if (user is null)
            return false;

        return string.Equals(user.Email?.Trim(), AdminEmail, StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.UserName?.Trim(), AdminEmail, StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.UserName?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSuperAdmin(ClaimsPrincipal user)
    {
        var roleNames = user.Claims
            .Where(x => x.Type == PermissionClaimType || x.Type == ClaimTypes.Role)
            .Select(x => x.Value.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        if (roleNames.Any(x => string.Equals(x, AdminRoleName, StringComparison.OrdinalIgnoreCase)))
            return true;

        var email = user.FindFirstValue(ClaimTypes.Email);
        var name = user.FindFirstValue(ClaimTypes.Name);
        return string.Equals(email?.Trim(), AdminEmail, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<bool> IsSuperAdminAsync(ClaimsPrincipal user)
    {
        if (IsSuperAdmin(user))
            return true;

        var userIdValue = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var userId))
            return false;

        var dbUser = await userManager.FindByIdAsync(userId.ToString());
        if (dbUser is null || !dbUser.IsActive)
            return false;

        var roles = await userManager.GetRolesAsync(dbUser);
        return roles.Any(x => string.Equals(x, AdminRoleName, StringComparison.OrdinalIgnoreCase));
    }

    private static List<string> NormalizeStrings(IEnumerable<string>? values)
    {
        return values?
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];
    }
}
