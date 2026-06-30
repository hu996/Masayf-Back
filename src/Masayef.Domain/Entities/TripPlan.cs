using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class TripPlan : BaseEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public Guid CityId { get; set; }
    public City? City { get; set; }
    public decimal Budget { get; set; }
    public int DaysCount { get; set; }
    public int PersonsCount { get; set; }
    public TripType TripType { get; set; }
    public decimal TotalEstimatedCost { get; set; }
    public decimal RemainingBudget { get; set; }
    public string? Notes { get; set; }
    public ICollection<TripPlanScenario> Scenarios { get; set; } = new List<TripPlanScenario>();
}
