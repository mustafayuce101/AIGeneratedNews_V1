namespace NewsPlatform.Domain.Entities;

public class LiveBlogEntry : BaseEntity
{
    public Guid ArticleId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string BodyHtml { get; private set; } = string.Empty;
    public Guid AuthorId { get; private set; }
    public bool IsPinned { get; private set; }
    public bool IsBreaking { get; private set; }

    public Article? Article { get; private set; }

    private LiveBlogEntry() { }

    public static LiveBlogEntry Create(Guid articleId, string title, string bodyHtml, Guid authorId)
    {
        return new LiveBlogEntry
        {
            ArticleId = articleId,
            Title = title,
            BodyHtml = bodyHtml,
            AuthorId = authorId
        };
    }

    public void Pin(bool pinned)
    {
        IsPinned = pinned;
        SetUpdated();
    }

    public void MarkBreaking(bool breaking)
    {
        IsBreaking = breaking;
        SetUpdated();
    }
}
