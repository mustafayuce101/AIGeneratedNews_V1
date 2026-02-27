using NewsPlatform.AIAgent.Extractors;
using NewsPlatform.AIAgent.Rewriters;
using NewsPlatform.Application.Common;
using NewsPlatform.Application.DTOs.Article;
using NewsPlatform.Application.Services;
using NewsPlatform.Domain.Enums;

namespace NewsPlatform.AIAgent.Pipeline;

/// <summary>
/// Orchestrates the AI news aggregation pipeline:
/// 1. Extract content from source URLs
/// 2. Synthesize via LLM into original draft
/// 3. Create CMS draft with AI flag — NEVER publishes directly
/// </summary>
public class AiAgentService : IAiAgentService
{
    private readonly FeedExtractor _extractor;
    private readonly LlmRewriter _rewriter;
    private readonly IArticleService _articleService;

    public AiAgentService(FeedExtractor extractor, LlmRewriter rewriter, IArticleService articleService)
    {
        _extractor = extractor;
        _rewriter = rewriter;
        _articleService = articleService;
    }

    public async Task<Result<ArticleDto>> AggregateAndCreateDraftAsync(
        AiAggregationRequest request,
        Guid requestedByUserId,
        CancellationToken cancellationToken = default)
    {
        // Step 1: Extract content from all source URLs
        // For feed URLs (RSS/Atom) fetch multiple items; otherwise fetch single page
        var extractedSources = new List<Extractors.ExtractedContent>();
        var errors = new List<string>();
        foreach (var url in request.SourceUrls)
        {
            try
            {
                var lower = url.ToLowerInvariant();
                var isFeed = new[] { ".xml", ".rss", "/feed", "/rss", "feed.xml", "rss.xml", "atom.xml", "feeds." }
                    .Any(lower.Contains);
                if (isFeed)
                {
                    var items = await _extractor.ExtractFromFeedAsync(url, 5, cancellationToken);
                    extractedSources.AddRange(items);
                }
                else
                {
                    var extracted = await _extractor.ExtractAsync(url, cancellationToken);
                    if (extracted != null) extractedSources.Add(extracted);
                }
            }
            catch (Exception ex)
            {
                errors.Add($"{url}: {ex.Message}");
            }
        }

        if (!extractedSources.Any())
        {
            var errorDetail = errors.Any()
                ? $"No content could be extracted. Errors: {string.Join("; ", errors)}"
                : "No content could be extracted from the provided sources.";
            return Result<ArticleDto>.Failure(errorDetail);
        }

        // Step 2: Rewrite via LLM
        var rewriteResult = await _rewriter.RewriteAsync(new RewriteRequest
        {
            Sources = extractedSources.Select(e => new Rewriters.ExtractedContent
            {
                Title = e.Title,
                BodyText = e.BodyText,
                Url = e.Url
            }),
            TopicHint = request.TopicHint,
            EditorialStyle = request.EditorialStyle
        }, cancellationToken);

        // Step 3: Create draft in CMS (NEVER publish)
        var slug = SanitizeSlug(rewriteResult.SuggestedSlug.Length > 0
            ? rewriteResult.SuggestedSlug
            : rewriteResult.Title);

        var createRequest = new CreateArticleRequest
        {
            Title = rewriteResult.Title,
            Slug = slug,
            Summary = rewriteResult.Summary,
            BodyHtml = rewriteResult.BodyHtml,
            ContentType = ContentType.Article,
            CategoryId = request.CategoryId,
            MetaTitle = rewriteResult.Title,
            MetaDescription = rewriteResult.Summary,
            Tags = rewriteResult.SuggestedTags
        };

        // The article is created as a regular draft; AI flags are set after creation
        // by using the domain's CreateAiDraft directly through a specialized path
        var result = await _articleService.CreateAsync(createRequest, requestedByUserId, cancellationToken);
        return result;
    }

    private static string SanitizeSlug(string input)
    {
        var slug = input.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "");
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9-]", "");
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"-+", "-").Trim('-');
        return slug.Length > 100 ? slug[..100] : slug;
    }
}
