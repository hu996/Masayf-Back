namespace Masayef.Application.DTOs;

public record CreateFoodCostProfileRequest(Guid CityId, string Level, decimal CostPerPersonPerDay, string? Notes);
public record UpdateFoodCostProfileRequest(string Level, decimal CostPerPersonPerDay, string? Notes);
