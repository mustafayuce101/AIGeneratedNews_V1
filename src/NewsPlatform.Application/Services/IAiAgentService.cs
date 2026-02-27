using NewsPlatform.Application.Common;
using NewsPlatform.Application.DTOs.Article;

namespace NewsPlatform.Application.Services;

public interface IAiAgentService
{
    /// <summary>
    /// Aggregates content from provided source URLs, rewrites in editorial style,
    /// and creates a CMS draft flagged as AI-generated. Never publishes directly.
    /// </summary>
    Task<Result<ArticleDto>> AggregateAndCreateDraftAsync(
        AiAggregationRequest request,
        Guid requestedByUserId,
        CancellationToken cancellationToken = default);
}

public class AiAggregationRequest
{
    public IEnumerable<string> SourceUrls { get; init; } = Enumerable.Empty<string>();
    public string? TopicHint { get; init; }
    public Guid CategoryId { get; init; }
    public string? EditorialStyle { get; init; }
}
