using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.DTOs.Admin;

namespace Masayef.Application.Interfaces;

public interface IAnalyticsService
{
    Task<ApiResponse<TrackPageViewResponse>> TrackPageViewAsync(string visitorKey, string pageKey, string? pageTitle, string? path, string? referrer, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default);
    Task<ApiResponse<AdminAnalyticsOverviewDto>> GetOverviewAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedResult<AdminPageViewDto>>> GetPageViewsAsync(PageViewSearchRequest request, CancellationToken cancellationToken = default);
}
