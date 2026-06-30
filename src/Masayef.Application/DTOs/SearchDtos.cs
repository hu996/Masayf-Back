using Masayef.Application.Common;
using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public class PlaceSearchRequest : PaginationRequest
{
    public Guid? CityId { get; set; }
    public Guid? AreaId { get; set; }
    public PlaceType? Type { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinCapacity { get; set; }
    public decimal? MinRating { get; set; }
}

public record PlaceSearchResultDto(
    Guid Id,
    Guid CityId,
    string CityName,
    Guid? AreaId,
    string? AreaName,
    string Name,
    PlaceType Type,
    string Description,
    string? Address,
    decimal? PriceFrom,
    decimal? PriceTo,
    decimal? PricePerNight,
    int? Capacity,
    decimal? AverageRating,
    decimal? DurationHours,
    string? Category,
    string? MainImageUrl);

public record PlaceDetailsDto(
    Guid Id,
    Guid CityId,
    string CityName,
    Guid? AreaId,
    string? AreaName,
    string Name,
    PlaceType Type,
    string Description,
    string? Address,
    decimal? Latitude,
    decimal? Longitude,
    decimal? PriceFrom,
    decimal? PriceTo,
    decimal? PricePerNight,
    int? Capacity,
    decimal? AverageRating,
    decimal? DurationHours,
    string? Category,
    IReadOnlyList<PlaceImageDto> Images,
    PlaceRatingSummaryDto RatingSummary,
    IReadOnlyList<PlaceReviewDto> Reviews);
