using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;

    public AnalyticsService(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        this.db = db;
        this.currentUser = currentUser;
    }

    public async Task<ApiResponse<TrackPageViewResponse>> TrackPageViewAsync(string visitorKey, string pageKey, string? pageTitle, string? path, string? referrer, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(visitorKey))
            return ApiResponse<TrackPageViewResponse>.Fail("Visitor key is required.", statusCode: 400);

        if (string.IsNullOrWhiteSpace(pageKey))
            return ApiResponse<TrackPageViewResponse>.Fail("Page key is required.", statusCode: 400);

        var entity = new SitePageView
        {
            VisitorKey = visitorKey.Trim(),
            PageKey = pageKey.Trim(),
            PageTitle = string.IsNullOrWhiteSpace(pageTitle) ? null : pageTitle.Trim(),
            Path = string.IsNullOrWhiteSpace(path) ? null : path.Trim(),
            Referrer = string.IsNullOrWhiteSpace(referrer) ? null : referrer.Trim(),
            UserId = currentUser.UserId,
            IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim(),
            UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent.Trim()
        };

        db.SitePageViews.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<TrackPageViewResponse>.Ok(new TrackPageViewResponse(entity.Id, entity.VisitorKey), "Tracked.");
    }

    public async Task<ApiResponse<AdminAnalyticsOverviewDto>> GetOverviewAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var from = fromDate ?? now.Date.AddDays(-30);
        var to = (toDate ?? now).Date.AddDays(1);

        var baseQuery = db.SitePageViews.AsNoTracking().Where(x => x.CreatedAt >= from && x.CreatedAt < to);
        var todayStart = now.Date;
        var todayEnd = todayStart.AddDays(1);
        var todayQuery = db.SitePageViews.AsNoTracking().Where(x => x.CreatedAt >= todayStart && x.CreatedAt < todayEnd);

        var topPages = await baseQuery
            .GroupBy(x => x.PageKey)
            .Select(g => new AdminTopPageDto
            {
                PageKey = g.Key,
                PageTitle = g.OrderByDescending(x => x.CreatedAt).Select(x => x.PageTitle).FirstOrDefault(),
                Path = g.OrderByDescending(x => x.CreatedAt).Select(x => x.Path).FirstOrDefault(),
                Views = g.Count(),
                UniqueVisitors = g.Select(x => x.VisitorKey).Distinct().Count(),
                LastViewedAt = g.Max(x => x.CreatedAt)
            })
            .OrderByDescending(x => x.Views)
            .ThenByDescending(x => x.UniqueVisitors)
            .Take(10)
            .ToListAsync(cancellationToken);

        var dailyTraffic = await baseQuery
            .GroupBy(x => x.CreatedAt.Date)
            .Select(g => new
            {
                Day = g.Key,
                PageViews = g.Count(),
                UniqueVisitors = g.Select(x => x.VisitorKey).Distinct().Count()
            })
            .ToListAsync(cancellationToken);

        var stats = new AdminAnalyticsOverviewDto
        {
            TotalPageViews = await baseQuery.CountAsync(cancellationToken),
            UniqueVisitors = await baseQuery.Select(x => x.VisitorKey).Distinct().CountAsync(cancellationToken),
            TodayPageViews = await todayQuery.CountAsync(cancellationToken),
            TodayUniqueVisitors = await todayQuery.Select(x => x.VisitorKey).Distinct().CountAsync(cancellationToken),
            TopPages = topPages,
            DailyTraffic = dailyTraffic
                .OrderBy(x => x.Day)
                .Select(x => new AdminDailyTrafficDto
                {
                    Day = DateOnly.FromDateTime(x.Day),
                    PageViews = x.PageViews,
                    UniqueVisitors = x.UniqueVisitors
                })
                .ToList()
        };

        return ApiResponse<AdminAnalyticsOverviewDto>.Ok(stats);
    }

    public async Task<ApiResponse<PagedResult<AdminPageViewDto>>> GetPageViewsAsync(PageViewSearchRequest request, CancellationToken cancellationToken = default)
    {
        var query = db.SitePageViews
            .AsNoTracking()
            .Include(x => x.User)
            .AsQueryable();

        if (request.FromDate.HasValue)
            query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
        if (request.ToDate.HasValue)
            query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));

        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            var term = request.Query.Trim();
            query = query.Where(x =>
                x.PageKey.Contains(term) ||
                (x.PageTitle != null && x.PageTitle.Contains(term)) ||
                (x.Path != null && x.Path.Contains(term)) ||
                (x.Referrer != null && x.Referrer.Contains(term)) ||
                x.VisitorKey.Contains(term) ||
                (x.User != null && ((x.User.FullName != null && x.User.FullName.Contains(term)) || (x.User.UserName != null && x.User.UserName.Contains(term)))));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new AdminPageViewDto
            {
                Id = x.Id,
                VisitorKey = x.VisitorKey,
                PageKey = x.PageKey,
                PageTitle = x.PageTitle,
                Path = x.Path,
                Referrer = x.Referrer,
                UserName = x.User != null ? x.User.FullName : null,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return ApiResponse<PagedResult<AdminPageViewDto>>.Ok(new PagedResult<AdminPageViewDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        });
    }
}
