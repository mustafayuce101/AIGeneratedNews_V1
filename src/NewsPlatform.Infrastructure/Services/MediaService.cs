using NewsPlatform.Application.Common;
using NewsPlatform.Application.Services;
using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Enums;
using NewsPlatform.Domain.Interfaces;

namespace NewsPlatform.Infrastructure.Services;

public class MediaService : IMediaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly string _uploadPath;

    public MediaService(IUnitOfWork unitOfWork, string uploadPath)
    {
        _unitOfWork = unitOfWork;
        _uploadPath = uploadPath;
    }

    public async Task<Result<MediaUploadResult>> UploadAsync(Stream fileStream, string fileName,
        string mimeType, Guid uploadedByUserId, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var safeFileName = $"{Guid.NewGuid()}{extension}";
        var storagePath = Path.Combine(_uploadPath, safeFileName);

        Directory.CreateDirectory(_uploadPath);
        using var fs = File.Create(storagePath);
        await fileStream.CopyToAsync(fs, cancellationToken);

        var mediaType = mimeType.StartsWith("image/") ? MediaType.Image
            : mimeType.StartsWith("video/") ? MediaType.Video
            : MediaType.Document;

        var media = Media.Create(fileName, storagePath, $"/media/{safeFileName}",
            mediaType, fs.Length, mimeType, uploadedByUserId);

        await _unitOfWork.Media.AddAsync(media, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<MediaUploadResult>.Success(new MediaUploadResult
        {
            Id = media.Id,
            PublicUrl = media.PublicUrl,
            FileName = media.FileName
        });
    }

    public async Task<Result> UpdateMetadataAsync(Guid mediaId, string? altText, string? caption,
        CancellationToken cancellationToken = default)
    {
        var media = await _unitOfWork.Media.GetByIdAsync(mediaId, cancellationToken);
        if (media == null) return Result.Failure("Media not found.");
        media.UpdateMetadata(altText, caption);
        _unitOfWork.Media.Update(media);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid mediaId, CancellationToken cancellationToken = default)
    {
        var media = await _unitOfWork.Media.GetByIdAsync(mediaId, cancellationToken);
        if (media == null) return Result.Failure("Media not found.");

        if (File.Exists(media.StoragePath))
            File.Delete(media.StoragePath);

        _unitOfWork.Media.Remove(media);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
