using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Interfaces;

public interface ITripPlannerService
{
    Task<ApiResponse<TripPlannerResponse>> GenerateAsync(TripPlannerGenerateRequest request);
    Task<ApiResponse<List<ActivityAlternativeDto>>> GetActivityAlternativesAsync(ActivityAlternativeRequest request);
}
