using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Masayef.Infrastructure.Services;

public class AuthTokenService : IAuthTokenService
{
    private const string AdminRoleName = "Admin";
    private const string AdminEmail = "admin@masayef.local";

    private readonly UserManager<ApplicationUser> userManager;
    private readonly IConfiguration configuration;

    public AuthTokenService(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        this.userManager = userManager;
        this.configuration = configuration;
    }

    public async Task<AuthResponse> BuildTokenAsync(ApplicationUser user)
    {
        var roles = (await userManager.GetRolesAsync(user)).ToList();
        if (IsAdminAccount(user) && !roles.Any(x => string.Equals(x, AdminRoleName, StringComparison.OrdinalIgnoreCase)))
        {
            roles.Add(AdminRoleName);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName)
        };

        claims.AddRange(roles.Distinct(StringComparer.OrdinalIgnoreCase).Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var expires = DateTime.UtcNow.AddDays(7);
        var token = new JwtSecurityToken(
            configuration["Jwt:Issuer"],
            configuration["Jwt:Audience"],
            claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expires, user.FullName, user.Email ?? string.Empty, roles.Distinct(StringComparer.OrdinalIgnoreCase).ToList());
    }

    private static bool IsAdminAccount(ApplicationUser user)
    {
        return string.Equals(user.Email?.Trim(), AdminEmail, StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.UserName?.Trim(), AdminEmail, StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.UserName?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);
    }
}
