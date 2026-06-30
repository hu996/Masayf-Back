using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class City : BaseEntity
{
    public Guid GovernorateId { get; set; }
    public Governorate? Governorate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? MainImageUrl { get; set; }
    public bool SuitableForFamilies { get; set; }
    public bool SuitableForYouth { get; set; }
    public bool SuitableForKids { get; set; }
    public int CrowdLevel { get; set; }
    public int PriceLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<CityImage> Images { get; set; } = new List<CityImage>();
    public ICollection<CityArea> Areas { get; set; } = new List<CityArea>();
}
