using Masayef.Domain.Enums;
namespace Masayef.Application.DTOs;
public record PlaceDto(Guid Id, Guid CityId, string CityName, Guid? AreaId, string? AreaName, string Name, PlaceType Type, string Description, decimal? PriceFrom, decimal? PriceTo, bool IsVerified, ModerationStatus Status);
public record CreatePlaceRequest(Guid CityId, Guid? AreaId, string Name, PlaceType Type, string Description, string? Address, decimal? Latitude, decimal? Longitude, decimal? PriceFrom, decimal? PriceTo);
public record UpdatePlaceRequest(
    Guid CityId,
    Guid? AreaId,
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
    bool IsActive);
public record ApproveRequest(Guid Id, string? AdminNote);
public record RejectRequest(Guid Id, string Reason);
public record CreatePlaceReviewRequest(int CleanlinessRate, int PriceRate, int CrowdRate, int FamilyRate, int SafetyRate, int ValueForMoneyRate, string? Comment, DateTime VisitDate);
public record PlaceReviewDto(Guid Id, string UserName, int CleanlinessRate, int PriceRate, int CrowdRate, int FamilyRate, int SafetyRate, int ValueForMoneyRate, decimal AverageRate, string? Comment, DateTime VisitDate, DateTime CreatedAt);
public record PlaceRatingSummaryDto(decimal AverageRating, int ReviewsCount);
public record PlaceImageDto(Guid Id, string ImageUrl, string? Caption, bool IsMain, int SortOrder);
public record UpdatePlaceImageRequest(string? Caption, int? SortOrder, bool? IsMain);
