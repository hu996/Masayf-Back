using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class SavedDestination : BaseEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string? ClientId { get; set; }
    public Guid CityId { get; set; }
    public City? City { get; set; }
}
