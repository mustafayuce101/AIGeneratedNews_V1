using NewsPlatform.Application.Common;

namespace NewsPlatform.Application.Services;

public interface IMediaService
{
    Task<Result<MediaUploadResult>> UploadAsync(Stream fileStream, string fileName,
        string mimeType, Guid uploadedByUserId, CancellationToken cancellationToken = default);
    Task<Result> UpdateMetadataAsync(Guid mediaId, string? altText, string? caption,
        CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid mediaId, CancellationToken cancellationToken = default);
}

public class MediaUploadResult
{
    public Guid Id { get; init; }
    public string PublicUrl { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
}
