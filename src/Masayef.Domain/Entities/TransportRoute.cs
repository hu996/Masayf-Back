using Masayef.Domain.Common;
using Masayef.Domain.Enums;
namespace Masayef.Domain.Entities;
public class TransportRoute : BaseEntity
{
    public Guid FromGovernorateId { get; set; }
    public Governorate? FromGovernorate { get; set; }
    public Guid ToCityId { get; set; }
    public City? ToCity { get; set; }
    public TransportType TransportType { get; set; }
    public decimal MinCost { get; set; }
    public decimal MaxCost { get; set; }
    public decimal DurationHours { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
}
