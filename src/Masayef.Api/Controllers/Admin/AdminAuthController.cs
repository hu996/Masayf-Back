using Masayef.Application.DTOs.Admin;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Route("api/Admin/Auth")]
public class AdminAuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IAuthTokenService authTokenService;
    private readonly IAdminPermissionService permissionService;

    public AdminAuthController(UserManager<ApplicationUser> userManager, IAuthTokenService authTokenService, IAdminPermissionService permissionService)
    {
        this.userManager = userManager;
        this.authTokenService = authTokenService;
        this.permissionService = permissionService;
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(AdminLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
            return Ok(Masayef.Application.Common.ApiResponse<AuthResponse>.Fail("اسم المستخدم وكلمة المرور مطلوبان", statusCode: 400));

        var user = await userManager.FindByNameAsync(request.UserName.Trim());
        if (user is null)
            user = await userManager.FindByEmailAsync(request.UserName.Trim());

        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            return Ok(Masayef.Application.Common.ApiResponse<AuthResponse>.Fail("بيانات دخول الإدارة غير صحيحة", statusCode: 401));

        if (!user.IsActive)
            return Ok(Masayef.Application.Common.ApiResponse<AuthResponse>.Fail("الحساب الإداري غير مفعل", statusCode: 403));

        if (!await permissionService.HasAnyAccessAsync(user.Id))
            return Ok(Masayef.Application.Common.ApiResponse<AuthResponse>.Fail("هذا الحساب لا يملك صلاحية الدخول للإدارة", statusCode: 403));

        return Ok(Masayef.Application.Common.ApiResponse<AuthResponse>.Ok(await authTokenService.BuildTokenAsync(user)));
    }
}
