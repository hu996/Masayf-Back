namespace Masayef.Application.DTOs;

public class TrackPageViewRequest
{
    public string PageKey { get; set; } = string.Empty;
    public string? PageTitle { get; set; }
    public string? Path { get; set; }
    public string? Referrer { get; set; }
    public string? VisitorKey { get; set; }
}

public class TrackPageViewResponse
{
    public TrackPageViewResponse()
    {
    }

    public TrackPageViewResponse(Guid id, string visitorKey)
    {
        Id = id;
        VisitorKey = visitorKey;
    }

    public Guid Id { get; set; }
    public string VisitorKey { get; set; } = string.Empty;
}
