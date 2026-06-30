using Masayef.Application.Common;
using Masayef.Application.DTOs;
namespace Masayef.Application.Interfaces;
public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);
    Task<ApiResponse<AuthResponse>> SocialLoginAsync(SocialLoginRequest request);
}
