using NewsPlatform.Domain.Enums;

namespace NewsPlatform.Domain.Entities;

public class Media : BaseEntity
{
    public string FileName { get; private set; } = string.Empty;
    public string StoragePath { get; private set; } = string.Empty;
    public string PublicUrl { get; private set; } = string.Empty;
    public string? AltText { get; private set; }
    public string? Caption { get; private set; }
    public MediaType MediaType { get; private set; }
    public long FileSizeBytes { get; private set; }
    public string MimeType { get; private set; } = string.Empty;
    public int? Width { get; private set; }
    public int? Height { get; private set; }
    public Guid UploadedByUserId { get; private set; }

    private Media() { }

    public static Media Create(string fileName, string storagePath, string publicUrl,
        MediaType mediaType, long fileSizeBytes, string mimeType, Guid uploadedByUserId,
        int? width = null, int? height = null)
    {
        return new Media
        {
            FileName = fileName,
            StoragePath = storagePath,
            PublicUrl = publicUrl,
            MediaType = mediaType,
            FileSizeBytes = fileSizeBytes,
            MimeType = mimeType,
            UploadedByUserId = uploadedByUserId,
            Width = width,
            Height = height
        };
    }

    public void UpdateMetadata(string? altText, string? caption)
    {
        AltText = altText;
        Caption = caption;
        SetUpdated();
    }
}
