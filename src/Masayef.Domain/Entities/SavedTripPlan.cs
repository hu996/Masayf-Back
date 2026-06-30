using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class SavedTripPlan : BaseEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string? ClientId { get; set; }
    public Guid TripPlanId { get; set; }
    public TripPlan? TripPlan { get; set; }
    public string PlanSnapshotJson { get; set; } = string.Empty;
}
