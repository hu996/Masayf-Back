using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Interfaces;

public interface IFavoriteService
{
    Task<ApiResponse<bool>> AddAsync(Guid placeId);
    Task<ApiResponse<bool>> RemoveAsync(Guid placeId);
    Task<ApiResponse<List<FavoriteDto>>> GetAsync();
}
