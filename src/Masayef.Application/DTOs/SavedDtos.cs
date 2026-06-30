namespace Masayef.Application.DTOs;

public record SaveTripPlanRequest(Guid TripPlanId, string PlanSnapshotJson, string? ClientId);
public record SavedTripPlanDto(Guid Id, Guid TripPlanId, string PlanSnapshotJson, DateTime CreatedAt);

public record SaveDestinationRequest(string? ClientId);
public record SavedDestinationDto(Guid Id, Guid CityId, string CityName, string? ImageUrl, DateTime CreatedAt);
