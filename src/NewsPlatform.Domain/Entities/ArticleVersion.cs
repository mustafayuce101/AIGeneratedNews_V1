namespace NewsPlatform.Domain.Entities;

/// <summary>
/// Immutable snapshot of article content at time of publish.
/// Enables content versioning and rollback.
/// </summary>
public class ArticleVersion : BaseEntity
{
    public Guid ArticleId { get; private set; }
    public int VersionNumber { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string BodyHtml { get; private set; } = string.Empty;
    public string? MetaDescription { get; private set; }
    public Guid ChangedByUserId { get; private set; }
    public string? ChangeNote { get; private set; }

    public Article? Article { get; private set; }

    private ArticleVersion() { }

    public static ArticleVersion Snapshot(Article article, Guid changedByUserId, string? changeNote = null)
    {
        return new ArticleVersion
        {
            ArticleId = article.Id,
            VersionNumber = article.Version,
            Title = article.Title,
            BodyHtml = article.BodyHtml,
            MetaDescription = article.MetaDescription,
            ChangedByUserId = changedByUserId,
            ChangeNote = changeNote
        };
    }
}
