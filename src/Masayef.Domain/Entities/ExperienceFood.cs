using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class ExperienceFood : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public ExperienceFoodType FoodType { get; set; }
    public decimal? AverageCostPerDay { get; set; }
    public int? DaysCount { get; set; }
    public int? PeopleCount { get; set; }
    public decimal? ExtraFoodCost { get; set; }
    public decimal TotalCost { get; set; }
    public CostRange? CostRange { get; set; }
    public bool IsApproximate { get; set; }
}
