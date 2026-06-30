using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Interfaces;

public interface IGoogleAuthService
{
    Task<ApiResponse<AuthResponse>> GoogleLoginAsync(GoogleLoginRequest request);
}
