using NewsPlatform.Domain.Entities;

namespace NewsPlatform.Domain.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IEnumerable<Category>> GetActiveWithSubcategoriesAsync(CancellationToken cancellationToken = default);
}
