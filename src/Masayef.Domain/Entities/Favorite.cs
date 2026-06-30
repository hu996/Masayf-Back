using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class Favorite : BaseEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public Guid PlaceId { get; set; }
    public Place? Place { get; set; }
}
