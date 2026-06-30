using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class ExperienceOtherCost : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public string CostName { get; set; } = string.Empty;
    public ExperienceOtherCostType CostType { get; set; }
    public decimal Amount { get; set; }
    public bool IsApproximate { get; set; }
    public string? Notes { get; set; }
}
