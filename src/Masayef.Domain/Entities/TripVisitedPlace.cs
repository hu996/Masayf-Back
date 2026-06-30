using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class TripVisitedPlace : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public Guid PlaceId { get; set; }
    public Place? Place { get; set; }
    public DateTime? VisitDate { get; set; }
    public decimal Cost { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}
