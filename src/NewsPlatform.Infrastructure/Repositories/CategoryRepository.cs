using Microsoft.EntityFrameworkCore;
using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Interfaces;
using NewsPlatform.Infrastructure.Data;

namespace NewsPlatform.Infrastructure.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);

    public async Task<IEnumerable<Category>> GetActiveWithSubcategoriesAsync(
        CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(c => c.SubCategories.Where(s => s.IsActive))
            .Where(c => c.IsActive && c.ParentCategoryId == null)
            .OrderBy(c => c.SortOrder)
            .ToListAsync(cancellationToken);
}
