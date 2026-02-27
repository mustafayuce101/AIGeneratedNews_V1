using NewsPlatform.Domain.Enums;

namespace NewsPlatform.Application.DTOs.Article;

public class ArticleDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Subtitle { get; init; }
    public string? Summary { get; init; }
    public string BodyHtml { get; init; } = string.Empty;
    public ContentType ContentType { get; init; }
    public ArticleStatus Status { get; init; }
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }
    public string? CanonicalUrl { get; init; }
    public string? FocusKeyword { get; init; }
    public int SeoScore { get; init; }
    public string? SeoHints { get; init; }
    public Guid AuthorId { get; init; }
    public Guid CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public string? FeaturedImageUrl { get; init; }
    public DateTime? PublishedAt { get; init; }
    public DateTime? ScheduledPublishAt { get; init; }
    public bool IsAiGenerated { get; init; }
    public string? AiSourceReferences { get; init; }
    public string? AiUncertaintyFlags { get; init; }
    public int Version { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public IEnumerable<string> Tags { get; init; } = Enumerable.Empty<string>();
}

public class ArticleListDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Summary { get; init; }
    public ArticleStatus Status { get; init; }
    public ContentType ContentType { get; init; }
    public string? CategoryName { get; init; }
    public string? FeaturedImageUrl { get; init; }
    public Guid AuthorId { get; init; }
    public int SeoScore { get; init; }
    public bool IsAiGenerated { get; init; }
    public DateTime? PublishedAt { get; init; }
    public DateTime CreatedAt { get; init; }
}

public class CreateArticleRequest
{
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Subtitle { get; init; }
    public string? Summary { get; init; }
    public string BodyHtml { get; init; } = string.Empty;
    public ContentType ContentType { get; init; }
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }
    public string? FocusKeyword { get; init; }
    public Guid CategoryId { get; init; }
    public Guid? FeaturedImageId { get; init; }
    public IEnumerable<string> Tags { get; init; } = Enumerable.Empty<string>();
}

public class UpdateArticleRequest : CreateArticleRequest
{
    public Guid Id { get; init; }
}

public class PublishArticleRequest
{
    public Guid ArticleId { get; init; }
}

public class ScheduleArticleRequest
{
    public Guid ArticleId { get; init; }
    public DateTime PublishAt { get; init; }
}
