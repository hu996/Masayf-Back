using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/Explore")]
public class ExploreController : ControllerBase
{
    private readonly IApplicationDbContext db;

    public ExploreController(IApplicationDbContext db)
    {
        this.db = db;
    }

    [HttpGet("Overview")]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
    {
        var featuredCities = await BuildFeaturedCitiesAsync(cancellationToken);
        var recentExperiences = await BuildRecentExperiencesAsync(cancellationToken);
        var popularPlaces = await BuildPopularPlacesAsync(cancellationToken);

        var highlights = new List<string>
        {
            "البحث متاح للضيوف بدون تسجيل دخول.",
            "التجارب المعروضة هنا منشورة بعد المراجعة فقط.",
            "الاختيارات مرتبة حسب الملاءمة والميزانية والتقييم."
        };

        return Ok(ApiResponse<ExploreOverviewDto>.Ok(
            new ExploreOverviewDto(featuredCities, recentExperiences, popularPlaces, highlights)));
    }

    private async Task<IReadOnlyList<FeaturedCityDto>> BuildFeaturedCitiesAsync(CancellationToken cancellationToken)
    {
        var approvedExperiences = db.TripExperiences
            .Where(x => x.Status == ModerationStatus.Approved && x.AllowUseInSearch);

        var cities = await db.Cities
            .Include(x => x.Governorate)
            .Where(x => x.IsActive)
            .Select(x => new
            {
                City = x,
                ExperienceCount = approvedExperiences.Count(e => e.CityId == x.Id),
                AverageRating = approvedExperiences.Where(e => e.CityId == x.Id).Average(e => (decimal?)e.Rating) ?? 0
            })
            .OrderByDescending(x => x.ExperienceCount)
            .ThenByDescending(x => x.AverageRating)
            .ThenBy(x => x.City.PriceLevel)
            .ThenBy(x => x.City.Name)
            .Take(8)
            .ToListAsync(cancellationToken);

        return cities.Select(x => new FeaturedCityDto(
            x.City.Id,
            x.City.Name,
            x.City.Governorate?.Name ?? string.Empty,
            x.City.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ImageUrl).FirstOrDefault() ?? x.City.MainImageUrl,
            x.City.CrowdLevel,
            x.City.PriceLevel,
            x.ExperienceCount,
            decimal.Round(x.AverageRating, 2),
            BuildCitySummary(x.City.Name, x.ExperienceCount, x.AverageRating))).ToList();
    }

    private async Task<IReadOnlyList<TripExperienceDto>> BuildRecentExperiencesAsync(CancellationToken cancellationToken)
    {
        return await db.TripExperiences
            .Include(x => x.City)
            .Include(x => x.User)
            .Where(x => x.Status == ModerationStatus.Approved && x.AllowUseInSearch)
            .OrderByDescending(x => x.CreatedAt)
            .Take(6)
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
    }

    private async Task<IReadOnlyList<PlaceSearchResultDto>> BuildPopularPlacesAsync(CancellationToken cancellationToken)
    {
        return await db.Places
            .Include(x => x.City)
            .Include(x => x.Area)
            .Include(x => x.Images)
            .Where(x => x.IsActive && (x.IsVerified || x.Status == ModerationStatus.Approved))
            .OrderByDescending(x => x.AverageRating ?? 0)
            .ThenBy(x => x.PriceFrom ?? x.PricePerNight ?? x.PriceTo ?? decimal.MaxValue)
            .Take(8)
            .Select(x => new PlaceSearchResultDto(
                x.Id,
                x.CityId,
                x.City!.Name,
                x.AreaId,
                x.Area != null ? x.Area.Name : null,
                x.Name,
                x.Type,
                x.Description,
                x.Address,
                x.PriceFrom,
                x.PriceTo,
                x.PricePerNight,
                x.Capacity,
                x.AverageRating,
                x.DurationHours,
                x.Category,
                x.Images.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault()))
            .ToListAsync(cancellationToken);
    }

    private static string BuildCitySummary(string cityName, int experienceCount, decimal averageRating)
    {
        if (experienceCount == 0)
            return $"مدينة {cityName} لسه محتاجة تجارب أكثر علشان التوصيات تبقى أذكى.";

        return averageRating >= 4
            ? $"مدينة {cityName} عليها {experienceCount} تجربة منشورة ومتوسطة تقييمها عالية."
            : $"مدينة {cityName} عليها {experienceCount} تجربة منشورة ومرشحة حسب الميزانية والتقييم.";
    }
}
