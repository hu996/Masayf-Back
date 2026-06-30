using Google.Apis.Auth;
using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Masayef.Infrastructure.Services;

public class GoogleAuthService : IGoogleAuthService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IAuthTokenService authTokenService;
    private readonly IConfiguration configuration;
    private readonly ILogger<GoogleAuthService> logger;

    public GoogleAuthService(
        UserManager<ApplicationUser> userManager,
        IAuthTokenService authTokenService,
        IConfiguration configuration,
        ILogger<GoogleAuthService> logger)
    {
        this.userManager = userManager;
        this.authTokenService = authTokenService;
        this.configuration = configuration;
        this.logger = logger;
    }

    public async Task<ApiResponse<AuthResponse>> GoogleLoginAsync(GoogleLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.IdToken))
            return ApiResponse<AuthResponse>.Fail("رمز تسجيل الدخول من جوجل مطلوب.", statusCode: 400);

        var clientId = configuration["SocialAuth:Google:ClientId"];
        if (string.IsNullOrWhiteSpace(clientId))
        {
            logger.LogError("Google login attempted without SocialAuth:Google:ClientId configuration.");
            return ApiResponse<AuthResponse>.Fail("إعدادات تسجيل الدخول عبر جوجل غير مكتملة.", statusCode: 500);
        }

        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(
                request.IdToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [clientId],
                    ExpirationTimeClockTolerance = TimeSpan.FromMinutes(2),
                    IssuedAtClockTolerance = TimeSpan.FromMinutes(2)
                });
        }
        catch (InvalidJwtException ex)
        {
            logger.LogWarning(ex, "Invalid Google id_token received.");
            return ApiResponse<AuthResponse>.Fail("رمز تسجيل الدخول من جوجل غير صالح.", statusCode: 401);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while validating Google id_token.");
            return ApiResponse<AuthResponse>.Fail("تعذر التحقق من تسجيل الدخول عبر جوجل.", statusCode: 401);
        }

        if (string.IsNullOrWhiteSpace(payload.Email) || !payload.EmailVerified)
            return ApiResponse<AuthResponse>.Fail("حساب جوجل غير مؤكد.", statusCode: 401);

        var email = payload.Email.Trim();
        var subject = payload.Subject?.Trim();
        if (string.IsNullOrWhiteSpace(subject))
            return ApiResponse<AuthResponse>.Fail("تعذر التحقق من حساب جوجل.", statusCode: 401);

        var displayName = string.IsNullOrWhiteSpace(payload.Name)
            ? email.Split('@')[0]
            : payload.Name.Trim();

        var user = await userManager.FindByEmailAsync(email);
        var isNewUser = false;
        if (user is null)
        {
            user = new ApplicationUser
            {
                FullName = displayName,
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                IsActive = true
            };

            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                logger.LogWarning("Failed to create user from Google login for {Email}. Errors: {Errors}", email, string.Join(" | ", createResult.Errors.Select(x => x.Description)));
                return ApiResponse<AuthResponse>.Fail("فشل إنشاء الحساب.", createResult.Errors.Select(x => x.Description).ToList());
            }

            isNewUser = true;
            await userManager.AddToRoleAsync(user, "User");
        }
        else
        {
            var needsUpdate = false;
            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                needsUpdate = true;
            }

            if (string.IsNullOrWhiteSpace(user.FullName))
            {
                user.FullName = displayName;
                needsUpdate = true;
            }

            if (needsUpdate)
            {
                var updateResult = await userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    logger.LogWarning("Failed to update user during Google login for {Email}. Errors: {Errors}", email, string.Join(" | ", updateResult.Errors.Select(x => x.Description)));
                    return ApiResponse<AuthResponse>.Fail("فشل تحديث بيانات الحساب.", updateResult.Errors.Select(x => x.Description).ToList());
                }
            }
        }

        if (!user.IsActive)
            return ApiResponse<AuthResponse>.Fail("الحساب غير مفعل.", statusCode: 403);

        var existingLogin = await userManager.FindByLoginAsync("Google", subject);
        if (existingLogin is not null && existingLogin.Id != user.Id)
        {
            logger.LogWarning("Google subject {Subject} is already linked to another user.", subject);
            return ApiResponse<AuthResponse>.Fail("حساب جوجل مرتبط بحساب آخر.", statusCode: 409);
        }

        if (existingLogin is null)
        {
            var loginResult = await userManager.AddLoginAsync(user, new UserLoginInfo("Google", subject, "Google"));
            if (!loginResult.Succeeded)
            {
                logger.LogWarning("Failed to link Google login for {Email}. Errors: {Errors}", email, string.Join(" | ", loginResult.Errors.Select(x => x.Description)));
                if (isNewUser)
                    await userManager.DeleteAsync(user);

                return ApiResponse<AuthResponse>.Fail("فشل ربط حساب جوجل.", loginResult.Errors.Select(x => x.Description).ToList());
            }
        }

        var roles = await userManager.GetRolesAsync(user);
        if (roles.Count == 0)
            await userManager.AddToRoleAsync(user, "User");

        return ApiResponse<AuthResponse>.Ok(await authTokenService.BuildTokenAsync(user));
    }
}
