namespace Masayef.Application.Common;

public class PaginationRequest
{
    private const int MaxPageSize = 100;
    private int pageNumber = 1;
    private int pageSize = 20;

    public int PageNumber
    {
        get => pageNumber;
        set => pageNumber = value <= 0 ? 1 : value;
    }

    public int PageSize
    {
        get => pageSize;
        set => pageSize = value <= 0 ? 20 : Math.Min(value, MaxPageSize);
    }

    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; }
    public string SortDirection { get; set; } = "asc";
}
