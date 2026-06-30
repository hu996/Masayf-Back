using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public record BudgetPlannerRequest(
    decimal Budget,
    int PeopleCount,
    int DaysCount,
    TripType TripType,
    Guid? FromGovernorateId,
    Guid? CityId = null,
    string FoodLevel = "Economy",
    AccommodationType? PreferredAccommodationType = null,
    TransportType? PreferredTransport = null,
    string? TripTypeCode = null,
    string? FoodLevelCode = null,
    IReadOnlyList<string>? InterestCodes = null);

public record BudgetPlannerResponse(
    Guid SearchId,
    decimal Budget,
    int PeopleCount,
    int DaysCount,
    IReadOnlyList<BudgetCityRecommendationDto> Results,
    BudgetCityRecommendationDto? PrimaryRecommendation = null,
    IReadOnlyList<BudgetCityRecommendationDto> AlternativeRecommendations = null!)
{
    public IReadOnlyList<BudgetCityRecommendationDto> Cities => Results;
}

public record BudgetCityRecommendationDto(
    Guid CityId,
    string CityName,
    string? ImageUrl,
    int FitScore,
    bool IsWithinBudget,
    decimal EstimatedTotalCost,
    decimal RemainingBudget,
    CostBreakdownDto CostBreakdown,
    RecommendedAccommodationDto? RecommendedAccommodation,
    IReadOnlyList<RecommendedActivityDto> RecommendedActivities,
    int ExperienceCount,
    decimal AverageRating,
    IReadOnlyList<string> Badges,
    string Summary,
    RecommendationConfidenceDto Confidence,
    IReadOnlyList<RealTripExperiencePreviewDto> RealExperiences)
{
    public decimal EstimatedCost => EstimatedTotalCost;
    public decimal AccommodationCost => CostBreakdown.Accommodation;
    public decimal FoodCost => CostBreakdown.Food;
    public decimal TransportationCost => CostBreakdown.Transportation;
    public decimal ActivitiesCost => CostBreakdown.Activities;
    public int MatchScore => FitScore;
}

/// <summary>
/// Explains how complete the available pricing evidence is. It is not a live-availability guarantee.
/// </summary>
public record RecommendationConfidenceDto(
    string Level,
    string LabelAr,
    bool UsesFallbackEstimate,
    IReadOnlyList<string> Reasons);

public record BudgetDestinationCompareRequest(
    BudgetPlannerRequest Planner,
    IReadOnlyList<Guid> CityIds);

public record BudgetDestinationCompareResponse(
    decimal Budget,
    int PeopleCount,
    int DaysCount,
    IReadOnlyList<BudgetCityRecommendationDto> Results,
    IReadOnlyList<string> DecisionTips);

public record CostBreakdownDto(decimal Accommodation, decimal Transportation, decimal Food, decimal Activities, decimal Other);

public record RecommendedAccommodationDto(Guid PlaceId, string Name, string TypeCode, decimal PricePerNight, int? Capacity, decimal? Rating);

public record RecommendedActivityDto(
    Guid PlaceId,
    string Name,
    string CategoryCode,
    string CategoryNameAr,
    PlaceType Type,
    decimal Cost,
    decimal DurationHours,
    decimal Rating,
    string? ImageUrl)
{
    public decimal EstimatedCost => Cost;
}

public record RealTripExperiencePreviewDto(
    Guid Id,
    string Title,
    string CityName,
    DateTime StartDate,
    DateTime EndDate,
    int DaysCount,
    int PeopleCount,
    decimal TotalCost,
    int Rating,
    string Summary,
    string? CoverImageUrl,
    string? AuthorName,
    string? AuthorUserName,
    IReadOnlyList<string> ActivityNames,
    IReadOnlyList<string> VisitedPlaceNames);
