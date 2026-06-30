using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public class SaveExperienceDraftRequest
{
    public Guid DestinationId { get; set; }
    public Guid? AreaId { get; set; }
    public string? Title { get; set; }
    public DateTime? TripDate { get; set; }
    public int? Month { get; set; }
    public int? Year { get; set; }
    public int DaysCount { get; set; }
    public int NightsCount { get; set; }
    public int PeopleCount { get; set; }
    public TripType TripType { get; set; }
    public decimal? UserReportedTotalCost { get; set; }
    public CostAccuracyType CostAccuracyType { get; set; } = CostAccuracyType.Approximate;
    public bool HasPaidActivities { get; set; }
    public ExperienceTransportationRequest? Transportation { get; set; }
    public ExperienceAccommodationRequest? Accommodation { get; set; }
    public ExperienceFoodRequest? Food { get; set; }
    public List<ExperienceActivityRequest> Activities { get; set; } = new();
    public List<ExperienceOtherCostRequest> OtherCosts { get; set; } = new();
    public string? Description { get; set; }
    public string? BestThing { get; set; }
    public string? WorstThing { get; set; }
    public bool? RecommendToOthers { get; set; }
    public bool AllowUseInSearch { get; set; } = true;
    public int? OverallRating { get; set; }
    public int? CleanlinessRating { get; set; }
    public int? PriceRating { get; set; }
    public int? CrowdRating { get; set; }
    public int? FamilyFriendlyRating { get; set; }
    public int? YouthFriendlyRating { get; set; }
}

public class ExperienceTransportationRequest
{
    public ExperienceTransportationType TransportationType { get; set; }
    public string? FromLocation { get; set; }
    public string? ToLocation { get; set; }
    public decimal? PricePerPerson { get; set; }
    public int? PeopleCount { get; set; }
    public bool? IsRoundTrip { get; set; }
    public decimal? FuelCost { get; set; }
    public decimal? TollCost { get; set; }
    public decimal? ParkingCost { get; set; }
    public decimal? RoadExtraCost { get; set; }
    public decimal? ContributionCost { get; set; }
    public decimal? TotalCost { get; set; }
    public CostRange? CostRange { get; set; }
    public bool IsApproximate { get; set; }
}

public class ExperienceAccommodationRequest
{
    public ExperienceAccommodationType AccommodationType { get; set; }
    public string? PlaceName { get; set; }
    public string? AreaName { get; set; }
    public decimal? PricePerNight { get; set; }
    public int? NightsCount { get; set; }
    public int? RoomsCount { get; set; }
    public int? PeopleCount { get; set; }
    public bool? IncludesBreakfast { get; set; }
    public decimal? CleaningFees { get; set; }
    public decimal? UtilitiesCost { get; set; }
    public decimal? ServiceCost { get; set; }
    public decimal? ContributionCost { get; set; }
    public decimal? TotalCost { get; set; }
    public CostRange? CostRange { get; set; }
    public bool IsApproximate { get; set; }
}

public class ExperienceFoodRequest
{
    public ExperienceFoodType FoodType { get; set; }
    public decimal? AverageCostPerDay { get; set; }
    public int? DaysCount { get; set; }
    public int? PeopleCount { get; set; }
    public decimal? ExtraFoodCost { get; set; }
    public decimal? TotalCost { get; set; }
    public CostRange? CostRange { get; set; }
    public bool IsApproximate { get; set; }
}

public class ExperienceActivityRequest
{
    public string ActivityName { get; set; } = string.Empty;
    public ExperienceActivityType ActivityType { get; set; }
    public decimal PricePerPerson { get; set; }
    public int PeopleCount { get; set; }
    public int TimesCount { get; set; } = 1;
    public bool IsApproximate { get; set; }
    public string? Notes { get; set; }
}

public class ExperienceOtherCostRequest
{
    public string CostName { get; set; } = string.Empty;
    public ExperienceOtherCostType CostType { get; set; }
    public decimal Amount { get; set; }
    public bool IsApproximate { get; set; }
    public string? Notes { get; set; }
}

public record ExperienceCostSummaryDto(
    decimal TotalTransportationCost,
    decimal TotalAccommodationCost,
    decimal TotalFoodCost,
    decimal TotalActivitiesCost,
    decimal TotalOtherCost,
    decimal CalculatedTotalCost,
    decimal UserReportedTotalCost,
    decimal Difference,
    decimal CostPerPerson,
    decimal CostPerDay,
    decimal CostPerPersonPerDay,
    bool HasLargeDifference);

public record ExperienceRatingsDto(
    int Overall,
    int Cleanliness,
    int Prices,
    int Crowd,
    int FamilyFriendly,
    int YouthFriendly);

public record SmartExperienceDto(
    Guid Id,
    Guid DestinationId,
    string DestinationName,
    string Title,
    DateTime? TripDate,
    int? Month,
    int? Year,
    int DaysCount,
    int NightsCount,
    int PeopleCount,
    TripType TripType,
    ModerationStatus Status,
    CostAccuracyType CostAccuracyType,
    string? Description,
    string? BestThing,
    string? WorstThing,
    bool? RecommendToOthers,
    bool AllowUseInSearch,
    ExperienceRatingsDto Ratings,
    ExperienceCostSummaryDto Costs,
    ExperienceTransportationRequest? Transportation,
    ExperienceAccommodationRequest? Accommodation,
    ExperienceFoodRequest? Food,
    IReadOnlyList<ExperienceActivityRequest> Activities,
    IReadOnlyList<ExperienceOtherCostRequest> OtherCosts,
    IReadOnlyList<TripExperiencePhotoDto> Photos,
    string? RejectionReason,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
