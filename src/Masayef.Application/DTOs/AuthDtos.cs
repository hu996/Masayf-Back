namespace Masayef.Application.DTOs;
public record RegisterRequest(string FullName, string Email, string Phone, string Password);
public record LoginRequest(string Email, string Password);
public record SocialLoginRequest(string Provider, string Token);
public record GoogleLoginRequest(string IdToken);
public record AuthResponse(string Token, DateTime ExpiresAt, string FullName, string Email, IReadOnlyList<string> Roles);
