using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Net.Http;
using System.Security.Claims;
using System.Text.Json;
using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Masayef.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IConfiguration configuration;
    private readonly IHttpClientFactory httpClientFactory;
    private readonly IAuthTokenService authTokenService;
    private readonly ConfigurationManager<OpenIdConnectConfiguration> googleConfigurationManager = new(
        "https://accounts.google.com/.well-known/openid-configuration",
        new OpenIdConnectConfigurationRetriever());

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        IAuthTokenService authTokenService)
    {
        this.userManager = userManager;
        this.configuration = configuration;
        this.httpClientFactory = httpClientFactory;
        this.authTokenService = authTokenService;
    }

    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        var exists = await userManager.FindByEmailAsync(request.Email);
        if (exists is not null)
            return ApiResponse<AuthResponse>.Fail("البريد الإلكتروني مسجل بالفعل");

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email,
            PhoneNumber = request.Phone,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return ApiResponse<AuthResponse>.Fail("فشل إنشاء الحساب", result.Errors.Select(e => e.Description).ToList());

        await userManager.AddToRoleAsync(user, "User");
        return ApiResponse<AuthResponse>.Ok(await authTokenService.BuildTokenAsync(user));
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            return ApiResponse<AuthResponse>.Fail("بيانات الدخول غير صحيحة");

        if (!user.IsActive)
            return ApiResponse<AuthResponse>.Fail("الحساب غير مفعل");

        return ApiResponse<AuthResponse>.Ok(await authTokenService.BuildTokenAsync(user));
    }

    public async Task<ApiResponse<AuthResponse>> SocialLoginAsync(SocialLoginRequest request)
    {
        var provider = request.Provider.Trim().ToLowerInvariant() switch
        {
            "google" or "gmail" => "Google",
            "facebook" => "Facebook",
            _ => string.Empty
        };

        if (string.IsNullOrEmpty(provider))
            return ApiResponse<AuthResponse>.Fail("مزود تسجيل الدخول غير مدعوم.", statusCode: 400);

        if (string.IsNullOrWhiteSpace(request.Token))
            return ApiResponse<AuthResponse>.Fail("رمز تسجيل الدخول مطلوب.", statusCode: 400);

        SocialProfile? profile;
        try
        {
            profile = provider == "Google"
                ? await ValidateGoogleTokenAsync(request.Token)
                : await ValidateFacebookTokenAsync(request.Token);
        }
        catch (Exception ex) when (ex is SecurityTokenException or HttpRequestException or IOException or JsonException or ArgumentException)
        {
            profile = null;
        }

        if (profile is null)
            return ApiResponse<AuthResponse>.Fail("تعذر التحقق من حساب تسجيل الدخول.", statusCode: 401);

        var user = await userManager.FindByLoginAsync(provider, profile.Subject);
        var isNewUser = false;

        if (user is null && !string.IsNullOrWhiteSpace(profile.Email))
            user = await userManager.FindByEmailAsync(profile.Email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                FullName = profile.FullName,
                Email = profile.Email,
                UserName = profile.Email ?? $"{provider.ToLowerInvariant()}_{profile.Subject}",
                EmailConfirmed = profile.EmailVerified
            };

            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
                return ApiResponse<AuthResponse>.Fail("فشل إنشاء الحساب.", createResult.Errors.Select(x => x.Description).ToList());

            isNewUser = true;
            await userManager.AddToRoleAsync(user, "User");
        }

        if (!user.IsActive)
            return ApiResponse<AuthResponse>.Fail("الحساب غير مفعل.", statusCode: 403);

        var existingLogin = await userManager.FindByLoginAsync(provider, profile.Subject);
        if (existingLogin is null)
        {
            var loginResult = await userManager.AddLoginAsync(user, new UserLoginInfo(provider, profile.Subject, provider));
            if (!loginResult.Succeeded)
            {
                if (isNewUser)
                    await userManager.DeleteAsync(user);

                return ApiResponse<AuthResponse>.Fail("فشل ربط حساب تسجيل الدخول.", loginResult.Errors.Select(x => x.Description).ToList());
            }
        }

        return ApiResponse<AuthResponse>.Ok(await authTokenService.BuildTokenAsync(user));
    }

    private async Task<SocialProfile?> ValidateGoogleTokenAsync(string idToken)
    {
        var clientIds = GetGoogleClientIds();
        if (clientIds.Length == 0)
            return null;

        var openIdConfiguration = await googleConfigurationManager.GetConfigurationAsync(CancellationToken.None);
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuers = ["https://accounts.google.com", "accounts.google.com"],
            ValidateAudience = true,
            ValidAudiences = clientIds,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKeys = openIdConfiguration.SigningKeys,
            ClockSkew = TimeSpan.FromMinutes(2)
        };

        var tokenHandler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = tokenHandler.ValidateToken(idToken, validationParameters, out _);
        var subject = principal.FindFirstValue("sub");
        var email = principal.FindFirstValue("email");
        var emailVerified = bool.TryParse(principal.FindFirstValue("email_verified"), out var verified) && verified;
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(email) || !emailVerified)
            return null;

        var fullName = principal.FindFirstValue("name") ?? email.Split('@')[0];
        return new SocialProfile(subject, email, fullName, true);
    }

    private async Task<SocialProfile?> ValidateFacebookTokenAsync(string accessToken)
    {
        var appId = configuration["SocialAuth:Facebook:AppId"];
        var appSecret = configuration["SocialAuth:Facebook:AppSecret"];
        var version = configuration["SocialAuth:Facebook:GraphApiVersion"];
        if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(appSecret) || string.IsNullOrWhiteSpace(version))
            return null;

        var client = httpClientFactory.CreateClient();
        var appToken = Uri.EscapeDataString($"{appId}|{appSecret}");
        var encodedUserToken = Uri.EscapeDataString(accessToken);
        using var debugResponse = await client.GetAsync(
            $"https://graph.facebook.com/{version}/debug_token?input_token={encodedUserToken}&access_token={appToken}");
        if (!debugResponse.IsSuccessStatusCode)
            return null;

        using var debugJson = JsonDocument.Parse(await debugResponse.Content.ReadAsStringAsync());
        if (!debugJson.RootElement.TryGetProperty("data", out var data)
            || !data.TryGetProperty("is_valid", out var validElement)
            || !validElement.GetBoolean()
            || !data.TryGetProperty("app_id", out var tokenAppId)
            || tokenAppId.GetString() != appId
            || !data.TryGetProperty("user_id", out var userIdElement))
            return null;

        var subject = userIdElement.GetString();
        if (string.IsNullOrWhiteSpace(subject))
            return null;

        using var profileResponse = await client.GetAsync(
            $"https://graph.facebook.com/{version}/me?fields=id,name,email&access_token={encodedUserToken}");
        if (!profileResponse.IsSuccessStatusCode)
            return null;

        using var profileJson = JsonDocument.Parse(await profileResponse.Content.ReadAsStringAsync());
        var returnedId = profileJson.RootElement.GetProperty("id").GetString();
        if (returnedId != subject)
            return null;

        var fullName = profileJson.RootElement.TryGetProperty("name", out var nameElement)
            ? nameElement.GetString()
            : null;
        var email = profileJson.RootElement.TryGetProperty("email", out var emailElement)
            ? emailElement.GetString()
            : null;

        return new SocialProfile(subject, email, fullName ?? "Facebook User", false);
    }

    private string[] GetGoogleClientIds()
    {
        var clientId = configuration["SocialAuth:Google:ClientId"];
        var clientIds = configuration.GetSection("SocialAuth:Google:ClientIds").Get<string[]>() ?? Array.Empty<string>();
        if (!string.IsNullOrWhiteSpace(clientId))
            return [clientId, .. clientIds.Where(x => !string.IsNullOrWhiteSpace(x) && x != clientId)];

        return clientIds.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
    }

    private sealed record SocialProfile(string Subject, string? Email, string FullName, bool EmailVerified);
}
