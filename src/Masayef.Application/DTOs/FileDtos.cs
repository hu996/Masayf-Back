namespace Masayef.Application.DTOs;

public sealed record UploadedFileInput(Stream Content, string FileName, string ContentType, long Length);
