using NewsPlatform.Application.Common;
using NewsPlatform.Application.DTOs.Article;
using NewsPlatform.Domain.Enums;

namespace NewsPlatform.Application.Services;

public interface IArticleService
{
    Task<Result<ArticleDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ArticleDto>> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<ArticleListDto>>> GetPagedAsync(int page, int pageSize,
        ArticleStatus? status, Guid? categoryId, Guid? authorId, ContentType? contentType,
        CancellationToken cancellationToken = default);
    Task<Result<ArticleDto>> CreateAsync(CreateArticleRequest request, Guid currentUserId,
        CancellationToken cancellationToken = default);
    Task<Result<ArticleDto>> UpdateAsync(UpdateArticleRequest request, Guid currentUserId,
        CancellationToken cancellationToken = default);
    Task<Result> SubmitForReviewAsync(Guid articleId, Guid currentUserId,
        CancellationToken cancellationToken = default);
    Task<Result> PublishAsync(Guid articleId, Guid currentUserId,
        CancellationToken cancellationToken = default);
    Task<Result> ScheduleAsync(Guid articleId, DateTime publishAt, Guid currentUserId,
        CancellationToken cancellationToken = default);
    Task<Result> RejectAsync(Guid articleId, string reason, Guid currentUserId,
        CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid articleId, Guid currentUserId,
        CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<ArticleListDto>>> GetLatestPublishedAsync(int limit,
        CancellationToken cancellationToken = default);
}
