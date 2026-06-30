using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class SitePageView : BaseEntity
{
    public string VisitorKey { get; set; } = string.Empty;
    public string PageKey { get; set; } = string.Empty;
    public string? PageTitle { get; set; }
    public string? Path { get; set; }
    public string? Referrer { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
}
