using Masayef.Api.Authorization;
using Masayef.Application.Common;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.dashboard.view")]
[Route("api/Admin/Dashboard")]
public class AdminDashboardController : ControllerBase
{
    private readonly IApplicationDbContext db;

    public AdminDashboardController(IApplicationDbContext db)
    {
        this.db = db;
    }

    [HttpGet("Overview")]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var weekStart = now.Date.AddDays(-7);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        var activeUsers = await db.Users.CountAsync(x => x.IsActive, cancellationToken);
        var newUsersThisWeek = await db.Users.CountAsync(x => x.CreatedAt >= weekStart, cancellationToken);
        var newUsersThisMonth = await db.Users.CountAsync(x => x.CreatedAt >= monthStart, cancellationToken);
        var citiesCount = await db.Cities.CountAsync(x => x.IsActive, cancellationToken);
        var governoratesCount = await db.Governorates.CountAsync(x => !x.IsDeleted, cancellationToken);
        var lookupTypesCount = await db.LookupTypes.CountAsync(x => x.IsActive, cancellationToken);
        var lookupItemsCount = await db.LookupItems.CountAsync(x => x.IsActive && !x.IsDeleted, cancellationToken);
        var totalExperiencesCount = await db.TripExperiences.CountAsync(cancellationToken);
        var draftExperiencesCount = await db.TripExperiences.CountAsync(x => x.Status == ModerationStatus.Draft, cancellationToken);
        var pendingExperiencesCount = await db.TripExperiences.CountAsync(x => x.Status == ModerationStatus.Pending || x.Status == ModerationStatus.PendingReview, cancellationToken);
        var pendingReviewExperiencesCount = await db.TripExperiences.CountAsync(x => x.Status == ModerationStatus.PendingReview, cancellationToken);
        var publishedExperiencesCount = await db.TripExperiences.CountAsync(x => x.Status == ModerationStatus.Approved || x.Status == ModerationStatus.Published, cancellationToken);
        var rejectedExperiencesCount = await db.TripExperiences.CountAsync(x => x.Status == ModerationStatus.Rejected, cancellationToken);
        var flaggedExperiencesCount = await db.TripExperiences.CountAsync(x => x.Status == ModerationStatus.Flagged, cancellationToken);
        var totalPlacesCount = await db.Places.CountAsync(cancellationToken);
        var pendingPlacesCount = await db.Places.CountAsync(x => x.Status == ModerationStatus.Pending, cancellationToken);
        var approvedPlacesCount = await db.Places.CountAsync(x => x.Status == ModerationStatus.Approved, cancellationToken);
        var tripPlansCount = await db.TripPlans.CountAsync(cancellationToken);
        var tripPlansThisWeek = await db.TripPlans.CountAsync(x => x.CreatedAt >= weekStart, cancellationToken);
        var tripPlansThisMonth = await db.TripPlans.CountAsync(x => x.CreatedAt >= monthStart, cancellationToken);
        var experiencesThisWeek = await db.TripExperiences.CountAsync(x => x.CreatedAt >= weekStart, cancellationToken);
        var experiencesThisMonth = await db.TripExperiences.CountAsync(x => x.CreatedAt >= monthStart, cancellationToken);
        var placesAddedThisWeek = await db.Places.CountAsync(x => x.CreatedAt >= weekStart, cancellationToken);
        var placesAddedThisMonth = await db.Places.CountAsync(x => x.CreatedAt >= monthStart, cancellationToken);

        var topCities = await db.Cities
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => new AdminCityStatsDto(
                x.Id,
                x.Name,
                db.TripExperiences.Count(t => t.CityId == x.Id && (t.Status == ModerationStatus.Approved || t.Status == ModerationStatus.Published)),
                db.TripPlans.Count(t => t.CityId == x.Id),
                db.Places.Count(p => p.CityId == x.Id && p.IsActive)))
            .OrderByDescending(x => x.TripExperiencesCount)
            .ThenByDescending(x => x.TripPlansCount)
            .Take(8)
            .ToListAsync(cancellationToken);

        var experienceTrends = await BuildTrendAsync(db.TripExperiences, weekStart, now, cancellationToken);
        var tripPlanTrends = await BuildTrendAsync(db.TripPlans, weekStart, now, cancellationToken);

        var recentPendingExperiences = await db.TripExperiences
            .Include(x => x.City)
            .Include(x => x.User)
            .Where(x => x.Status == ModerationStatus.Pending || x.Status == ModerationStatus.PendingReview)
            .OrderByDescending(x => x.CreatedAt)
            .Take(8)
            .Select(x => new TripExperienceDto(
                x.Id,
                x.Title,
                x.City!.Name,
                x.StartDate,
                x.EndDate,
                x.DaysCount,
                x.PeopleCount,
                x.TotalCost,
                x.CostPerPerson,
                x.CostPerDay,
                x.SeasonType,
                x.Status,
                x.Rating,
                x.Summary,
                x.Photos.Where(p => p.IsCover).Select(p => p.ImageUrl).FirstOrDefault() ?? x.Photos.Select(p => p.ImageUrl).FirstOrDefault(),
                x.AllowUseInSearch,
                x.UserId,
                x.User!.FullName,
                x.User.UserName))
            .ToListAsync(cancellationToken);

        var data = new AdminDashboardOverviewDto(
            activeUsers,
            newUsersThisWeek,
            newUsersThisMonth,
            citiesCount,
            governoratesCount,
            lookupTypesCount,
            lookupItemsCount,
            totalExperiencesCount,
            draftExperiencesCount,
            pendingExperiencesCount,
            pendingReviewExperiencesCount,
            publishedExperiencesCount,
            rejectedExperiencesCount,
            flaggedExperiencesCount,
            totalPlacesCount,
            pendingPlacesCount,
            approvedPlacesCount,
            tripPlansCount,
            tripPlansThisWeek,
            tripPlansThisMonth,
            experiencesThisWeek,
            experiencesThisMonth,
            placesAddedThisWeek,
            placesAddedThisMonth,
            topCities,
            experienceTrends,
            tripPlanTrends,
            recentPendingExperiences);

        return Ok(ApiResponse<AdminDashboardOverviewDto>.Ok(data));
    }

    private static async Task<IReadOnlyList<AdminTrendDto>> BuildTrendAsync<TEntity>(
        IQueryable<TEntity> query,
        DateTime weekStart,
        DateTime now,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        var buckets = new List<(string Label, DateTime Start, DateTime End)>
        {
            ("آخر 7 أيام", weekStart, now),
            ("قبلها", now.AddDays(-14), weekStart)
        };

        var result = new List<AdminTrendDto>();
        foreach (var bucket in buckets)
        {
            var count = await query.CountAsync(x => EF.Property<DateTime>(x, "CreatedAt") >= bucket.Start && EF.Property<DateTime>(x, "CreatedAt") < bucket.End, cancellationToken);
            result.Add(new AdminTrendDto(bucket.Label, count));
        }

        return result;
    }
}
