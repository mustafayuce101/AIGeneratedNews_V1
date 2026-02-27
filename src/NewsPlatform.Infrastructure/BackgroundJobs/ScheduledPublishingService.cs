using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NewsPlatform.Domain.Enums;
using NewsPlatform.Infrastructure.Data;

namespace NewsPlatform.Infrastructure.BackgroundJobs;

/// <summary>
/// Polls every 60 seconds for articles with status=Scheduled whose publish time has passed,
/// then enqueues them for publishing via the background job queue.
/// This decouples the timer from the actual DB write, keeping the scheduler fast.
/// </summary>
public class ScheduledPublishingService : BackgroundService
{
    private readonly IBackgroundJobQueue _queue;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ScheduledPublishingService> _logger;
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(60);

    public ScheduledPublishingService(
        IBackgroundJobQueue queue,
        IServiceProvider serviceProvider,
        ILogger<ScheduledPublishingService> logger)
    {
        _queue = queue;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Scheduled publishing service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await EnqueueDueArticlesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scanning for scheduled articles.");
            }

            await Task.Delay(PollingInterval, stoppingToken).ContinueWith(_ => { }, stoppingToken);
        }
    }

    private async Task EnqueueDueArticlesAsync(CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var now = DateTime.UtcNow;
        var dueArticleIds = await context.Articles
            .Where(a => a.Status == ArticleStatus.Scheduled && a.ScheduledPublishAt <= now)
            .Select(a => a.Id)
            .ToListAsync(ct);

        if (dueArticleIds.Count == 0) return;

        _logger.LogInformation("Enqueueing {Count} scheduled article(s) for publish.", dueArticleIds.Count);

        foreach (var articleId in dueArticleIds)
        {
            // Capture articleId for the closure
            var id = articleId;
            await _queue.EnqueueAsync(async (sp, token) =>
            {
                var db = sp.GetRequiredService<ApplicationDbContext>();
                var article = await db.Articles.FindAsync(new object[] { id }, token);
                if (article is null || article.Status != ArticleStatus.Scheduled) return;

                // Use a system user ID for scheduled publishes (could be a dedicated system account)
                var systemUserId = Guid.Empty;
                article.Publish(systemUserId);
                await db.SaveChangesAsync(token);

                var logger = sp.GetRequiredService<ILogger<ScheduledPublishingService>>();
                logger.LogInformation("Auto-published scheduled article {ArticleId}: {Title}", id, article.Title);
            }, ct);
        }
    }
}
