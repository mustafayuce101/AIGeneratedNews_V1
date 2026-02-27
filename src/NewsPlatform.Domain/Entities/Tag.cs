namespace NewsPlatform.Domain.Entities;

public class Tag : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public ICollection<ArticleTag> ArticleTags { get; private set; } = new List<ArticleTag>();

    private Tag() { }

    public static Tag Create(string name, string slug) => new() { Name = name, Slug = slug };
}
