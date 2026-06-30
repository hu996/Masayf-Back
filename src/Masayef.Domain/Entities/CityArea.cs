using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class CityArea : BaseEntity
{
    public Guid CityId { get; set; }
    public City? City { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool NearBeach { get; set; }
    public int CrowdLevel { get; set; }
    public decimal AvgAccommodationPrice { get; set; }
}
