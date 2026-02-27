using Microsoft.AspNetCore.Mvc;
using NewsPlatform.Application.Services;

namespace NewsPlatform.API.Controllers.Public;

/// <summary>
/// Read-only public API. Consumed by the frontend. Returns only published content.
/// </summary>
[ApiController]
[Route("api/v1/articles")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _articleService;

    public ArticlesController(IArticleService articleService) => _articleService = articleService;

    [HttpGet]
    public async Task<IActionResult> GetLatest([FromQuery] int limit = 20)
    {
        var result = await _articleService.GetLatestPublishedAsync(Math.Min(limit, 100));
        return Ok(result.Value);
    }

    [HttpGet("{slug}")]
    [ResponseCache(Duration = 300, VaryByQueryKeys = new[] { "slug" })]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var result = await _articleService.GetBySlugAsync(slug);
        if (!result.IsSuccess) return NotFound();

        // Public endpoint only returns published content
        if (result.Value!.Status != Domain.Enums.ArticleStatus.Published)
            return NotFound();

        return Ok(new PublicArticleResponse(result.Value));
    }
}

// Projected response — excludes CMS-internal fields from public API
public record PublicArticleResponse(Application.DTOs.Article.ArticleDto Article)
{
    public Guid Id => Article.Id;
    public string Title => Article.Title;
    public string Slug => Article.Slug;
    public string? Subtitle => Article.Subtitle;
    public string? Summary => Article.Summary;
    public string BodyHtml => Article.BodyHtml;
    public string? MetaTitle => Article.MetaTitle;
    public string? MetaDescription => Article.MetaDescription;
    public string? CanonicalUrl => Article.CanonicalUrl;
    public string? CategoryName => Article.CategoryName;
    public string? FeaturedImageUrl => Article.FeaturedImageUrl;
    public DateTime? PublishedAt => Article.PublishedAt;
    public IEnumerable<string> Tags => Article.Tags;
}
