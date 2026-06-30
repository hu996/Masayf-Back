using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Interfaces;

public interface ISavedTripPlanService
{
    Task<ApiResponse<SavedTripPlanDto>> SaveAsync(SaveTripPlanRequest request);
    Task<ApiResponse<List<SavedTripPlanDto>>> GetAsync(string? clientId);
    Task<ApiResponse<SavedTripPlanDto>> GetByIdAsync(Guid id, string? clientId);
    Task<ApiResponse<bool>> DeleteAsync(Guid id, string? clientId);
}
