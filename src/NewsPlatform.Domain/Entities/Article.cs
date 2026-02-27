using NewsPlatform.Domain.Enums;
using NewsPlatform.Domain.Events;

namespace NewsPlatform.Domain.Entities;

public class Article : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Subtitle { get; private set; }
    public string? Summary { get; private set; }

    // Validated HTML content consumed by public site — never raw markup
    public string BodyHtml { get; private set; } = string.Empty;

    public ContentType ContentType { get; private set; }
    public ArticleStatus Status { get; private set; } = ArticleStatus.Draft;

    public string? MetaTitle { get; private set; }
    public string? MetaDescription { get; private set; }
    public string? CanonicalUrl { get; private set; }
    public string? FocusKeyword { get; private set; }

    // SEO score (0-100), recalculated on save
    public int SeoScore { get; private set; }
    public string? SeoHints { get; private set; }

    // Featured image
    public Guid? FeaturedImageId { get; private set; }
    public Media? FeaturedImage { get; private set; }

    public Guid AuthorId { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category? Category { get; private set; }

    public DateTime? PublishedAt { get; private set; }
    public DateTime? ScheduledPublishAt { get; private set; }

    // AI generation metadata
    public bool IsAiGenerated { get; private set; }
    public string? AiSourceReferences { get; private set; }
    public string? AiUncertaintyFlags { get; private set; }

    // Versioning: each publish creates a snapshot
    public int Version { get; private set; } = 1;

    public ICollection<ArticleTag> ArticleTags { get; private set; } = new List<ArticleTag>();
    public ICollection<ArticleVersion> Versions { get; private set; } = new List<ArticleVersion>();
    public ICollection<LiveBlogEntry> LiveBlogEntries { get; private set; } = new List<LiveBlogEntry>();

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Article() { }

    public static Article CreateDraft(string title, string slug, ContentType contentType,
        Guid authorId, Guid categoryId)
    {
        var article = new Article
        {
            Title = title,
            Slug = slug,
            ContentType = contentType,
            AuthorId = authorId,
            CategoryId = categoryId,
            Status = ArticleStatus.Draft
        };
        article._domainEvents.Add(new ArticleCreatedEvent(article.Id, article.AuthorId));
        return article;
    }

    public static Article CreateAiDraft(string title, string slug, ContentType contentType,
        Guid authorId, Guid categoryId, string sourceReferences, string? uncertaintyFlags)
    {
        var article = CreateDraft(title, slug, contentType, authorId, categoryId);
        article.IsAiGenerated = true;
        article.AiSourceReferences = sourceReferences;
        article.AiUncertaintyFlags = uncertaintyFlags;
        return article;
    }

    public void UpdateContent(string title, string slug, string? subtitle, string? summary,
        string bodyHtml, string? metaTitle, string? metaDescription, string? focusKeyword,
        string? canonicalUrl, Guid? featuredImageId)
    {
        Title = title;
        Slug = slug;
        Subtitle = subtitle;
        Summary = summary;
        BodyHtml = bodyHtml;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        FocusKeyword = focusKeyword;
        CanonicalUrl = canonicalUrl;
        FeaturedImageId = featuredImageId;
        SetUpdated();
    }

    public void SetSeoScore(int score, string hints)
    {
        SeoScore = score;
        SeoHints = hints;
        SetUpdated();
    }

    public void SubmitForReview()
    {
        if (Status != ArticleStatus.Draft && Status != ArticleStatus.Rejected)
            throw new InvalidOperationException("Only drafts or rejected articles can be submitted for review.");
        Status = ArticleStatus.PendingReview;
        SetUpdated();
    }

    public void Publish(Guid publishedByUserId)
    {
        if (Status != ArticleStatus.PendingReview && Status != ArticleStatus.Draft)
            throw new InvalidOperationException("Article must be in review or draft to publish.");

        Status = ArticleStatus.Published;
        PublishedAt = DateTime.UtcNow;
        Version++;
        SetUpdated();
        _domainEvents.Add(new ArticlePublishedEvent(Id, publishedByUserId, PublishedAt.Value));
    }

    public void Schedule(DateTime publishAt)
    {
        if (publishAt <= DateTime.UtcNow)
            throw new ArgumentException("Scheduled publish time must be in the future.");
        Status = ArticleStatus.Scheduled;
        ScheduledPublishAt = publishAt;
        SetUpdated();
    }

    public void Reject(string reason)
    {
        Status = ArticleStatus.Rejected;
        SetUpdated();
    }

    public void Archive()
    {
        Status = ArticleStatus.Archived;
        SetUpdated();
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}
