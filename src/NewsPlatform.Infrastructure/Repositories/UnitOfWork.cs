using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Interfaces;
using NewsPlatform.Infrastructure.Data;

namespace NewsPlatform.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private bool _disposed;

    public IArticleRepository Articles { get; }
    public ICategoryRepository Categories { get; }
    public IRepository<Tag> Tags { get; }
    public IRepository<Media> Media { get; }
    public IRepository<NavigationItem> NavigationItems { get; }
    public IRepository<PageLayout> PageLayouts { get; }
    public IRepository<SiteSetting> SiteSettings { get; }
    public IRepository<AuditLog> AuditLogs { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Articles = new ArticleRepository(context);
        Categories = new CategoryRepository(context);
        Tags = new Repository<Tag>(context);
        Media = new Repository<Media>(context);
        NavigationItems = new Repository<NavigationItem>(context);
        PageLayouts = new Repository<PageLayout>(context);
        SiteSettings = new Repository<SiteSetting>(context);
        AuditLogs = new Repository<AuditLog>(context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (!_disposed)
        {
            _context.Dispose();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}
