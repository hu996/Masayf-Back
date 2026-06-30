using Masayef.Application.Common;
using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public record CreateTripExpenseItemRequest(ExpenseCategory Category, decimal Amount, string? Note);
public record CreateTripVisitedPlaceRequest(Guid PlaceId, DateTime? VisitDate, decimal Cost, int Rating, string? Comment);
public record CreateTripAccommodationRequest(
    string AccommodationType,
    Guid? AreaId,
    int NightsCount,
    decimal PricePerNight,
    int RoomsCount,
    int BedsCount,
    bool WasClean,
    bool NearBeach,
    string? Comment,
    int CleanlinessRate = 0);

public record CreateTripRatingRequest(
    int SeaCleanliness,
    int Prices,
    int CrowdLevel,
    int Safety,
    int Transportation,
    int FamilyFriendly,
    int KidsFriendly,
    int ValueForMoney,
    bool Recommend);

public record CreateTripExperiencePhotoRequest(string ImageUrl, string? Caption, bool IsCover);

public record CreateTripExperienceRequest(
    Guid CityId,
    Guid? AreaId,
    string Title,
    DateTime StartDate,
    DateTime EndDate,
    int PeopleCount,
    int AdultsCount,
    int ChildrenCount,
    TripType TripType,
    TransportType TransportType,
    int Rating,
    string Summary,
    CreateTripAccommodationRequest? Accommodation,
    CreateTripRatingRequest? TripRating,
    List<CreateTripExpenseItemRequest> Expenses,
    List<CreateTripVisitedPlaceRequest> VisitedPlaces,
    List<CreateTripExperiencePhotoRequest>? Photos = null,
    bool AllowUseInSearch = true);

public class TripExperienceSearchRequest : PaginationRequest
{
    public Guid? CityId { get; set; }
    public decimal? MaxBudget { get; set; }
    public int? DaysCount { get; set; }
    public int? PeopleCount { get; set; }
    public int? MinRating { get; set; }
    public TripType? TripType { get; set; }
}

public record TripExperienceDto(
    Guid Id,
    string Title,
    string CityName,
    DateTime StartDate,
    DateTime EndDate,
    int DaysCount,
    int PeopleCount,
    decimal TotalCost,
    decimal CostPerPerson,
    decimal CostPerDay,
    SeasonType SeasonType,
    ModerationStatus Status,
    int Rating,
    string Summary,
    string? CoverImageUrl,
    bool AllowUseInSearch,
    Guid UserId,
    string? AuthorName,
    string? AuthorUserName);

public record TripExperienceDetailsDto(
    Guid Id,
    string Title,
    string CityName,
    string? AreaName,
    DateTime StartDate,
    DateTime EndDate,
    int DaysCount,
    int PeopleCount,
    int AdultsCount,
    int ChildrenCount,
    TripType TripType,
    TransportType TransportType,
    decimal TotalCost,
    int Rating,
    string Summary,
    TripAccommodationDto? Accommodation,
    IReadOnlyList<TripExpenseItemDto> Expenses,
    IReadOnlyList<TripVisitedPlaceDto> VisitedPlaces,
    TripRatingDto? TripRating,
    IReadOnlyList<TripExperiencePhotoDto> Photos,
    Guid UserId,
    string? AuthorName,
    string? AuthorUserName);

public record TripAccommodationDto(string AccommodationType, Guid? AreaId, int NightsCount, decimal PricePerNight, decimal TotalPrice, bool NearBeach, int CleanlinessRate, string? Comment);
public record TripExpenseItemDto(ExpenseCategory Category, decimal Amount, string? Note);
public record TripVisitedPlaceDto(Guid PlaceId, string? PlaceName, decimal Cost, int Rating, string? Comment);
public record TripRatingDto(int BeachCleanliness, int Prices, int Safety, int Transportation, int FamilyFriendly, int KidsFriendly, int ValueForMoney, bool Recommend);
public record TripExperiencePhotoDto(Guid Id, string ImageUrl, string? Caption, bool IsCover, int SortOrder);
public record UpdateTripExperiencePhotoRequest(string? Caption, int? SortOrder, bool? IsCover);
