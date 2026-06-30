using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class FoodCostProfile : BaseEntity
{
    public Guid CityId { get; set; }
    public City? City { get; set; }
    public string Level { get; set; } = string.Empty;
    public decimal CostPerPersonPerDay { get; set; }
    public string? Notes { get; set; }
}
