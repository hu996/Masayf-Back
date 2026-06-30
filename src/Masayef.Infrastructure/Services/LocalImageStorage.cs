using Masayef.Application.Interfaces;
using Microsoft.Extensions.Hosting;

namespace Masayef.Infrastructure.Services;

public sealed class LocalImageStorage : IImageStorage
{
    private static readonly IReadOnlyDictionary<string, string> AllowedTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp"
    };

    private readonly string uploadsDirectory;

    public LocalImageStorage(IHostEnvironment environment)
    {
        uploadsDirectory = Path.Combine(environment.ContentRootPath, "wwwroot", "uploads", "images");
    }

    public async Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        if (!AllowedTypes.TryGetValue(contentType, out var extension))
            throw new InvalidOperationException("Only JPEG, PNG, and WebP images are allowed.");

        Directory.CreateDirectory(uploadsDirectory);
        var storedName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadsDirectory, storedName);

        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        await content.CopyToAsync(output, cancellationToken);
        return $"/uploads/images/{storedName}";
    }

    public Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default)
    {
        if (!imageUrl.StartsWith("/uploads/images/", StringComparison.OrdinalIgnoreCase))
            return Task.CompletedTask;

        var fileName = Path.GetFileName(imageUrl);
        var fullPath = Path.GetFullPath(Path.Combine(uploadsDirectory, fileName));
        var root = Path.GetFullPath(uploadsDirectory) + Path.DirectorySeparatorChar;
        if (fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}
