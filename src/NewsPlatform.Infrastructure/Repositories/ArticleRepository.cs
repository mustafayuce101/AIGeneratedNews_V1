using Microsoft.EntityFrameworkCore;
using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Enums;
using NewsPlatform.Domain.Interfaces;
using NewsPlatform.Infrastructure.Data;

namespace NewsPlatform.Infrastructure.Repositories;

public class ArticleRepository : Repository<Article>, IArticleRepository
{
    public ArticleRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Article?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.Category)
            .Include(a => a.FeaturedImage)
            .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
            .FirstOrDefaultAsync(a => a.Slug == slug, cancellationToken);

    public async Task<(IEnumerable<Article> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, ArticleStatus? status = null, Guid? categoryId = null,
        Guid? authorId = null, ContentType? contentType = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(a => a.Category)
            .Include(a => a.FeaturedImage)
            .AsQueryable();

        if (status.HasValue) query = query.Where(a => a.Status == status.Value);
        if (categoryId.HasValue) query = query.Where(a => a.CategoryId == categoryId.Value);
        if (authorId.HasValue) query = query.Where(a => a.AuthorId == authorId.Value);
        if (contentType.HasValue) query = query.Where(a => a.ContentType == contentType.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IEnumerable<Article>> GetPublishedByCategoryAsync(Guid categoryId, int limit,
        CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.FeaturedImage)
            .Where(a => a.CategoryId == categoryId && a.Status == ArticleStatus.Published)
            .OrderByDescending(a => a.PublishedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Article>> GetLatestPublishedAsync(int limit,
        CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.Category)
            .Include(a => a.FeaturedImage)
            .Where(a => a.Status == ArticleStatus.Published)
            .OrderByDescending(a => a.PublishedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);

    public async Task<Article?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.Category)
            .Include(a => a.FeaturedImage)
            .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
            .Include(a => a.LiveBlogEntries)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
}
