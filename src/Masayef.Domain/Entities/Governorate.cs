using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class Governorate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<City> Cities { get; set; } = new List<City>();
}
