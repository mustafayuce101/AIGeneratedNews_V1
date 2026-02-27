using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Enums;

namespace NewsPlatform.Domain.Interfaces;

public interface IArticleRepository : IRepository<Article>
{
    Task<Article?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Article> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, ArticleStatus? status = null, Guid? categoryId = null,
        Guid? authorId = null, ContentType? contentType = null,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Article>> GetPublishedByCategoryAsync(Guid categoryId, int limit,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Article>> GetLatestPublishedAsync(int limit,
        CancellationToken cancellationToken = default);
    Task<Article?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}
