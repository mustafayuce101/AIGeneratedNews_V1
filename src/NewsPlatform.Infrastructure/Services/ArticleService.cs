using NewsPlatform.Application.Common;
using NewsPlatform.Application.DTOs.Article;
using NewsPlatform.Application.Services;
using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Enums;
using NewsPlatform.Domain.Interfaces;

namespace NewsPlatform.Infrastructure.Services;

public class ArticleService : IArticleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISeoAnalysisService _seoAnalysis;
    private readonly IAuditService _audit;

    public ArticleService(IUnitOfWork unitOfWork, ISeoAnalysisService seoAnalysis, IAuditService audit)
    {
        _unitOfWork = unitOfWork;
        _seoAnalysis = seoAnalysis;
        _audit = audit;
    }

    public async Task<Result<ArticleDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetWithDetailsAsync(id, cancellationToken);
        if (article == null) return Result<ArticleDto>.Failure("Article not found.");
        return Result<ArticleDto>.Success(MapToDto(article));
    }

    public async Task<Result<ArticleDto>> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetBySlugAsync(slug, cancellationToken);
        if (article == null) return Result<ArticleDto>.Failure("Article not found.");
        return Result<ArticleDto>.Success(MapToDto(article));
    }

    public async Task<Result<PagedResult<ArticleListDto>>> GetPagedAsync(int page, int pageSize,
        ArticleStatus? status, Guid? categoryId, Guid? authorId, ContentType? contentType,
        CancellationToken cancellationToken = default)
    {
        var (items, total) = await _unitOfWork.Articles.GetPagedAsync(
            page, pageSize, status, categoryId, authorId, contentType, cancellationToken);

        return Result<PagedResult<ArticleListDto>>.Success(new PagedResult<ArticleListDto>
        {
            Items = items.Select(MapToListDto),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<Result<ArticleDto>> CreateAsync(CreateArticleRequest request, Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Articles.ExistsAsync(a => a.Slug == request.Slug, cancellationToken))
            return Result<ArticleDto>.Failure("An article with this slug already exists.");

        var article = Article.CreateDraft(request.Title, request.Slug,
            request.ContentType, currentUserId, request.CategoryId);

        article.UpdateContent(request.Title, request.Slug, request.Subtitle, request.Summary,
            request.BodyHtml, request.MetaTitle, request.MetaDescription,
            request.FocusKeyword, null, request.FeaturedImageId);

        ApplySeoScore(article, request);
        await SyncTags(article, request.Tags, cancellationToken);

        await _unitOfWork.Articles.AddAsync(article, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(currentUserId, "Create", "Article", article.Id,
            newValues: new { article.Title, article.Slug }, cancellationToken: cancellationToken);

        return Result<ArticleDto>.Success(MapToDto(article));
    }

    public async Task<Result<ArticleDto>> UpdateAsync(UpdateArticleRequest request, Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetWithDetailsAsync(request.Id, cancellationToken);
        if (article == null) return Result<ArticleDto>.Failure("Article not found.");

        if (article.Slug != request.Slug &&
            await _unitOfWork.Articles.ExistsAsync(a => a.Slug == request.Slug && a.Id != request.Id, cancellationToken))
            return Result<ArticleDto>.Failure("An article with this slug already exists.");

        article.UpdateContent(request.Title, request.Slug, request.Subtitle, request.Summary,
            request.BodyHtml, request.MetaTitle, request.MetaDescription,
            request.FocusKeyword, null, request.FeaturedImageId);

        ApplySeoScore(article, request);
        await SyncTags(article, request.Tags, cancellationToken);

        _unitOfWork.Articles.Update(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(currentUserId, "Update", "Article", article.Id,
            cancellationToken: cancellationToken);

        return Result<ArticleDto>.Success(MapToDto(article));
    }

    public async Task<Result> SubmitForReviewAsync(Guid articleId, Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetByIdAsync(articleId, cancellationToken);
        if (article == null) return Result.Failure("Article not found.");

        article.SubmitForReview();
        _unitOfWork.Articles.Update(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _audit.LogAsync(currentUserId, "SubmitForReview", "Article", articleId,
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> PublishAsync(Guid articleId, Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetByIdAsync(articleId, cancellationToken);
        if (article == null) return Result.Failure("Article not found.");

        // SEO gate: block publish if critical issues exist
        if (article.SeoScore < 30)
            return Result.Failure($"SEO score too low ({article.SeoScore}/100). Fix critical SEO issues before publishing.");

        // Create version snapshot before publishing
        var version = ArticleVersion.Snapshot(article, currentUserId, "Published");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        article.Publish(currentUserId);
        _unitOfWork.Articles.Update(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _audit.LogAsync(currentUserId, "Publish", "Article", articleId,
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ScheduleAsync(Guid articleId, DateTime publishAt, Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetByIdAsync(articleId, cancellationToken);
        if (article == null) return Result.Failure("Article not found.");

        article.Schedule(publishAt);
        _unitOfWork.Articles.Update(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RejectAsync(Guid articleId, string reason, Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetByIdAsync(articleId, cancellationToken);
        if (article == null) return Result.Failure("Article not found.");

        article.Reject(reason);
        _unitOfWork.Articles.Update(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _audit.LogAsync(currentUserId, "Reject", "Article", articleId,
            newValues: new { reason }, cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid articleId, Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.Articles.GetByIdAsync(articleId, cancellationToken);
        if (article == null) return Result.Failure("Article not found.");

        _unitOfWork.Articles.Remove(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _audit.LogAsync(currentUserId, "Delete", "Article", articleId,
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result<IEnumerable<ArticleListDto>>> GetLatestPublishedAsync(int limit,
        CancellationToken cancellationToken = default)
    {
        var articles = await _unitOfWork.Articles.GetLatestPublishedAsync(limit, cancellationToken);
        return Result<IEnumerable<ArticleListDto>>.Success(articles.Select(MapToListDto));
    }

    private void ApplySeoScore(Article article, CreateArticleRequest request)
    {
        var seoResult = _seoAnalysis.Analyze(new SeoAnalysisInput
        {
            Title = request.Title,
            MetaTitle = request.MetaTitle,
            MetaDescription = request.MetaDescription,
            BodyHtml = request.BodyHtml,
            FocusKeyword = request.FocusKeyword,
            Slug = request.Slug
        });

        var hintsJson = System.Text.Json.JsonSerializer.Serialize(seoResult.Hints);
        article.SetSeoScore(seoResult.Score, hintsJson);
    }

    private async Task SyncTags(Article article, IEnumerable<string> tagNames,
        CancellationToken cancellationToken)
    {
        article.ArticleTags.Clear();
        foreach (var name in tagNames.Where(t => !string.IsNullOrWhiteSpace(t)))
        {
            var slug = name.ToLowerInvariant().Replace(" ", "-");
            var existing = (await _unitOfWork.Tags.FindAsync(t => t.Slug == slug, cancellationToken))
                .FirstOrDefault();
            if (existing == null)
            {
                existing = Tag.Create(name, slug);
                await _unitOfWork.Tags.AddAsync(existing, cancellationToken);
            }
            article.ArticleTags.Add(new ArticleTag { ArticleId = article.Id, TagId = existing.Id });
        }
    }

    private static ArticleDto MapToDto(Article a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Slug = a.Slug,
        Subtitle = a.Subtitle,
        Summary = a.Summary,
        BodyHtml = a.BodyHtml,
        ContentType = a.ContentType,
        Status = a.Status,
        MetaTitle = a.MetaTitle,
        MetaDescription = a.MetaDescription,
        CanonicalUrl = a.CanonicalUrl,
        FocusKeyword = a.FocusKeyword,
        SeoScore = a.SeoScore,
        SeoHints = a.SeoHints,
        AuthorId = a.AuthorId,
        CategoryId = a.CategoryId,
        CategoryName = a.Category?.Name,
        FeaturedImageUrl = a.FeaturedImage?.PublicUrl,
        PublishedAt = a.PublishedAt,
        ScheduledPublishAt = a.ScheduledPublishAt,
        IsAiGenerated = a.IsAiGenerated,
        AiSourceReferences = a.AiSourceReferences,
        AiUncertaintyFlags = a.AiUncertaintyFlags,
        Version = a.Version,
        CreatedAt = a.CreatedAt,
        UpdatedAt = a.UpdatedAt,
        Tags = a.ArticleTags?.Select(at => at.Tag?.Name ?? "") ?? Enumerable.Empty<string>()
    };

    private static ArticleListDto MapToListDto(Article a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Slug = a.Slug,
        Summary = a.Summary,
        Status = a.Status,
        ContentType = a.ContentType,
        CategoryName = a.Category?.Name,
        FeaturedImageUrl = a.FeaturedImage?.PublicUrl,
        AuthorId = a.AuthorId,
        SeoScore = a.SeoScore,
        IsAiGenerated = a.IsAiGenerated,
        PublishedAt = a.PublishedAt,
        CreatedAt = a.CreatedAt
    };
}
