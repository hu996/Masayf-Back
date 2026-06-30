using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class TripPlanScenario : BaseEntity
{
    public Guid TripPlanId { get; set; }
    public TripPlan? TripPlan { get; set; }
    public ScenarioType ScenarioType { get; set; }
    public decimal AccommodationCost { get; set; }
    public decimal FoodCost { get; set; }
    public decimal TransportationCost { get; set; }
    public decimal AttractionsCost { get; set; }
    public decimal TotalCost { get; set; }
    public decimal RemainingBudget { get; set; }
    public bool IsOverBudget { get; set; }
    public string? WarningMessage { get; set; }
    public string? Notes { get; set; }
    public ICollection<TripPlanScenarioItem> Items { get; set; } = new List<TripPlanScenarioItem>();
}
