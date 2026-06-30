using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class PlaceImage : BaseEntity
{
    public Guid PlaceId { get; set; }
    public Place? Place { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public bool IsMain { get; set; }
    public int SortOrder { get; set; }
    public Guid? UploadedByUserId { get; set; }
}
