using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class ExperienceActivity : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public ExperienceActivityType ActivityType { get; set; }
    public decimal PricePerPerson { get; set; }
    public int PeopleCount { get; set; }
    public int TimesCount { get; set; }
    public decimal TotalCost { get; set; }
    public bool IsApproximate { get; set; }
    public string? Notes { get; set; }
}
