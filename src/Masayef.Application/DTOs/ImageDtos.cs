namespace Masayef.Application.DTOs;

public sealed record ImageUploadFile(Stream Content, string FileName, string ContentType, long Length);
public sealed record UploadedImageDto(Guid Id, string ImageUrl, bool IsMainOrCover, int SortOrder);
public sealed record ImageOrderRequest(IReadOnlyList<Guid> ImageIds);
