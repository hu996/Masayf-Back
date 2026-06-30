using Masayef.Application.Common;
using Masayef.Application.DTOs;
namespace Masayef.Application.Interfaces;
public interface IBudgetPlannerService
{
    Task<ApiResponse<BudgetPlannerResponse>> FindBestCitiesAsync(BudgetPlannerRequest request);
    Task<ApiResponse<BudgetDestinationCompareResponse>> CompareDestinationsAsync(BudgetDestinationCompareRequest request);
}
