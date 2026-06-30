using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class TripPlanScenarioItem : BaseEntity
{
    public Guid TripPlanScenarioId { get; set; }
    public TripPlanScenario? TripPlanScenario { get; set; }
    public Guid? PlaceId { get; set; }
    public Place? Place { get; set; }
    public TripPlanItemType ItemType { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public int DayNumber { get; set; }
    public string? Notes { get; set; }
}
