using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public record FeaturedCityDto(
    Guid Id,
    string Name,
    string GovernorateName,
    string? ImageUrl,
    int CrowdLevel,
    int PriceLevel,
    int ExperienceCount,
    decimal AverageExperienceRating,
    string Summary)
{
    public bool IsBudgetFriendly => PriceLevel <= 3;
}

public record ExploreOverviewDto(
    IReadOnlyList<FeaturedCityDto> FeaturedCities,
    IReadOnlyList<TripExperienceDto> RecentExperiences,
    IReadOnlyList<PlaceSearchResultDto> PopularPlaces,
    IReadOnlyList<string> Highlights);
