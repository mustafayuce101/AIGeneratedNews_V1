namespace NewsPlatform.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IArticleRepository Articles { get; }
    ICategoryRepository Categories { get; }
    IRepository<NewsPlatform.Domain.Entities.Tag> Tags { get; }
    IRepository<NewsPlatform.Domain.Entities.Media> Media { get; }
    IRepository<NewsPlatform.Domain.Entities.NavigationItem> NavigationItems { get; }
    IRepository<NewsPlatform.Domain.Entities.PageLayout> PageLayouts { get; }
    IRepository<NewsPlatform.Domain.Entities.SiteSetting> SiteSettings { get; }
    IRepository<NewsPlatform.Domain.Entities.AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
