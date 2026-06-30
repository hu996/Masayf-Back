using Masayef.Application.DTOs;
using Masayef.Domain.Entities;

namespace Masayef.Application.Interfaces;

public interface IAuthTokenService
{
    Task<AuthResponse> BuildTokenAsync(ApplicationUser user);
}
