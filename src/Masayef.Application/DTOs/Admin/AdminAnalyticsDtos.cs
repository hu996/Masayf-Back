using Masayef.Application.Common;

namespace Masayef.Application.DTOs.Admin;

public class AdminPageViewDto
{
    public Guid Id { get; set; }
    public string VisitorKey { get; set; } = string.Empty;
    public string PageKey { get; set; } = string.Empty;
    public string? PageTitle { get; set; }
    public string? Path { get; set; }
    public string? Referrer { get; set; }
    public string? UserName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminTopPageDto
{
    public string PageKey { get; set; } = string.Empty;
    public string? PageTitle { get; set; }
    public string? Path { get; set; }
    public int Views { get; set; }
    public int UniqueVisitors { get; set; }
    public DateTime LastViewedAt { get; set; }
}

public class AdminDailyTrafficDto
{
    public DateOnly Day { get; set; }
    public int PageViews { get; set; }
    public int UniqueVisitors { get; set; }
}

public class AdminAnalyticsOverviewDto
{
    public int TotalPageViews { get; set; }
    public int UniqueVisitors { get; set; }
    public int TodayPageViews { get; set; }
    public int TodayUniqueVisitors { get; set; }
    public IReadOnlyList<AdminTopPageDto> TopPages { get; set; } = Array.Empty<AdminTopPageDto>();
    public IReadOnlyList<AdminDailyTrafficDto> DailyTraffic { get; set; } = Array.Empty<AdminDailyTrafficDto>();
}

public class PageViewSearchRequest : PaginationRequest
{
    public string? Query { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
