using Masayef.Domain.Common;
using Masayef.Domain.Enums;
namespace Masayef.Domain.Entities;
public class AccommodationPriceProfile : BaseEntity
{
    public Guid CityId { get; set; }
    public City? City { get; set; }
    public Guid? AreaId { get; set; }
    public string AccommodationType { get; set; } = string.Empty;
    public SeasonType SeasonType { get; set; }
    public decimal MinPricePerNight { get; set; }
    public decimal AvgPricePerNight { get; set; }
    public decimal MaxPricePerNight { get; set; }
    public int MaxGuests { get; set; }
}
