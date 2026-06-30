using Masayef.Api.Authorization;
using Masayef.Application.Common;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.users.view")]
[Route("api/Admin/Users")]
public class AdminUsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly RoleManager<IdentityRole<Guid>> roleManager;
    private readonly IAdminPermissionService permissionService;

    public AdminUsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, IAdminPermissionService permissionService)
    {
        this.userManager = userManager;
        this.roleManager = roleManager;
        this.permissionService = permissionService;
    }

    [HttpGet("Roles")]
    public async Task<IActionResult> GetRoles(CancellationToken cancellationToken)
        => Ok(await permissionService.GetRolesAsync(cancellationToken));

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var query = userManager.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.FullName.Contains(term) || x.Email!.Contains(term) || x.UserName!.Contains(term));
        }

        var users = await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        var items = new List<AdminUserDto>();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);

            items.Add(new AdminUserDto(
                user.Id,
                user.FullName,
                user.UserName ?? string.Empty,
                user.Email ?? string.Empty,
                user.IsActive,
                roles.ToList(),
                user.CreatedAt));
        }

        return Ok(ApiResponse<List<AdminUserDto>>.Ok(items));
    }

    [AdminPermissionAuthorize("admin.users.create")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateAdminUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Ok(ApiResponse<AdminUserDto>.Fail("الاسم واسم المستخدم والبريد وكلمة المرور مطلوبة", statusCode: 400));

        var role = NormalizeRole(request.RoleName, request.Roles);
        if (string.IsNullOrWhiteSpace(role))
            return Ok(ApiResponse<AdminUserDto>.Fail("يجب اختيار نوع مستخدم واحد", statusCode: 400));

        if (await userManager.FindByNameAsync(request.UserName.Trim()) is not null)
            return Ok(ApiResponse<AdminUserDto>.Fail("اسم المستخدم مستخدم بالفعل"));
        if (await userManager.FindByEmailAsync(request.Email.Trim()) is not null)
            return Ok(ApiResponse<AdminUserDto>.Fail("البريد الإلكتروني مستخدم بالفعل"));

        if (!await roleManager.RoleExistsAsync(role))
            return Ok(ApiResponse<AdminUserDto>.Fail($"النوع غير موجود: {role}", statusCode: 400));

        var user = new ApplicationUser
        {
            FullName = request.FullName.Trim(),
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return Ok(ApiResponse<AdminUserDto>.Fail("فشل إنشاء المستخدم", result.Errors.Select(x => x.Description).ToList()));

        await userManager.AddToRoleAsync(user, role);

        return Ok(ApiResponse<AdminUserDto>.Ok(await ToDtoAsync(user), "تم إنشاء مستخدم الإدارة", 201));
    }

    [AdminPermissionAuthorize("admin.users.edit")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateAdminUserRequest request)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return Ok(ApiResponse<AdminUserDto>.Fail("المستخدم غير موجود", statusCode: 404));

        user.FullName = request.FullName.Trim();
        user.Email = request.Email.Trim();
        user.UserName = request.Email.Trim();
        user.IsActive = request.IsActive;
        user.EmailConfirmed = true;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return Ok(ApiResponse<AdminUserDto>.Fail("فشل تحديث المستخدم", updateResult.Errors.Select(x => x.Description).ToList()));

        var role = NormalizeRole(request.RoleName, request.Roles);
        if (string.IsNullOrWhiteSpace(role))
            return Ok(ApiResponse<AdminUserDto>.Fail("يجب اختيار نوع مستخدم واحد", statusCode: 400));

        if (!await roleManager.RoleExistsAsync(role))
            return Ok(ApiResponse<AdminUserDto>.Fail($"النوع غير موجود: {role}", statusCode: 400));

        var currentRoles = await userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
            await userManager.RemoveFromRolesAsync(user, currentRoles);

        await userManager.AddToRoleAsync(user, role);

        return Ok(ApiResponse<AdminUserDto>.Ok(await ToDtoAsync(user), "تم تحديث المستخدم"));
    }

    [AdminPermissionAuthorize("admin.users.edit")]
    [HttpPost("{id:guid}/ToggleActive")]
    public async Task<IActionResult> ToggleActive(Guid id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return Ok(ApiResponse<bool>.Fail("المستخدم غير موجود", statusCode: 404));

        user.IsActive = !user.IsActive;
        await userManager.UpdateAsync(user);
        return Ok(ApiResponse<bool>.Ok(true, user.IsActive ? "تم تفعيل المستخدم" : "تم إيقاف المستخدم"));
    }

    private static string? NormalizeRole(string? roleName, IReadOnlyList<string>? roles)
    {
        if (!string.IsNullOrWhiteSpace(roleName))
            return roleName.Trim();

        return roles?
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .FirstOrDefault();
    }

    private async Task<AdminUserDto> ToDtoAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new AdminUserDto(user.Id, user.FullName, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.IsActive, roles.ToList(), user.CreatedAt);
    }
}
