using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class TripExperiencePhoto : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public bool IsCover { get; set; }
    public int SortOrder { get; set; }
    public Guid? UploadedByUserId { get; set; }
}
