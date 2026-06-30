using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Interfaces;

public interface ISavedDestinationService
{
    Task<ApiResponse<bool>> SaveAsync(Guid cityId, SaveDestinationRequest request);
    Task<ApiResponse<List<SavedDestinationDto>>> GetAsync(string? clientId);
    Task<ApiResponse<bool>> DeleteAsync(Guid cityId, string? clientId);
}
