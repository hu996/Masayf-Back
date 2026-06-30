using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public record TripPlannerGenerateRequest(
    Guid CityId,
    decimal Budget,
    int DaysCount,
    int PersonsCount,
    TripType TripType,
    AccommodationType? PreferredAccommodationType,
    TransportType? PreferredTransportType,
    Guid? FromGovernorateId,
    string? TripTypeCode = null,
    string? PreferredAccommodationTypeCode = null,
    string? PreferredTransportTypeCode = null,
    IReadOnlyList<string>? InterestCodes = null);

public record ActivityAlternativeRequest(Guid CityId, Guid? CurrentActivityId, int DayNumber, decimal BudgetRemaining, string? InterestCodes);

public record ActivityAlternativeDto(
    Guid PlaceId,
    string Name,
    string CategoryCode,
    string CategoryNameAr,
    decimal Cost,
    decimal DurationHours,
    decimal Rating,
    string? ImageUrl);

public record TripPlannerResponse(
    Guid TripPlanId,
    CityPlanInfoDto City,
    string CityName,
    decimal Budget,
    bool AllScenariosOverBudget,
    IReadOnlyList<string> Warnings,
    IReadOnlyList<TripPlanScenarioDto> Scenarios,
    IReadOnlyList<ActivityAlternativeDto> AlternativeActivities);

public record CityPlanInfoDto(Guid Id, string Name, string? ImageUrl);

public record TripPlanScenarioDto(
    ScenarioType ScenarioType,
    IReadOnlyList<TripPlanItemDto> AccommodationSuggestions,
    IReadOnlyList<TripPlanItemDto> AttractionSuggestions,
    decimal AccommodationCost,
    decimal FoodCost,
    decimal TransportationCost,
    decimal AttractionsCost,
    decimal TotalCost,
    decimal RemainingBudget,
    bool IsOverBudget,
    string? WarningMessage,
    IReadOnlyList<string> Notes)
{
    public CostBreakdownDto CostBreakdown => new(AccommodationCost, TransportationCost, FoodCost, AttractionsCost, 0);
    public IReadOnlyList<DailyItineraryDto> DailyItinerary => AttractionSuggestions
        .GroupBy(x => x.DayNumber)
        .OrderBy(x => x.Key)
        .Select(x => new DailyItineraryDto(x.Key, x.ToList()))
        .ToList();
    public TripPlanItemDto? RecommendedAccommodation => AccommodationSuggestions.FirstOrDefault();
}

public record DailyItineraryDto(int DayNumber, IReadOnlyList<TripPlanItemDto> Items);

public record TripPlanItemDto(
    Guid? PlaceId,
    string Name,
    TripPlanItemType ItemType,
    decimal EstimatedCost,
    int DayNumber,
    decimal Score,
    string? Notes);
