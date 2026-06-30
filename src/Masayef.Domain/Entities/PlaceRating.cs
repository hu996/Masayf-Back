using Masayef.Domain.Common;
using Masayef.Domain.Enums;
namespace Masayef.Domain.Entities;
public class PlaceRating : BaseEntity
{
    public Guid PlaceId { get; set; }
    public Place? Place { get; set; }
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public int CleanlinessRate { get; set; }
    public int PriceRate { get; set; }
    public int CrowdRate { get; set; }
    public int FamilyRate { get; set; }
    public int SafetyRate { get; set; }
    public int ValueForMoneyRate { get; set; }
    public string? Comment { get; set; }
    public DateTime VisitDate { get; set; }
    public ModerationStatus Status { get; set; } = ModerationStatus.Pending;
}
