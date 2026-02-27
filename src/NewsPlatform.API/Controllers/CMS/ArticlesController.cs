using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPlatform.Application.DTOs.Article;
using NewsPlatform.Application.Services;
using NewsPlatform.Domain.Enums;
using System.Security.Claims;

namespace NewsPlatform.API.Controllers.CMS;

[ApiController]
[Route("api/cms/articles")]
[Authorize]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _articleService;

    public ArticlesController(IArticleService articleService) => _articleService = articleService;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] ArticleStatus? status = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] ContentType? contentType = null)
    {
        var authorId = IsEditor() ? GetCurrentUserId() : (Guid?)null;
        var result = await _articleService.GetPagedAsync(page, pageSize, status, categoryId, authorId, contentType);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _articleService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result.Error);
        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateArticleRequest request)
    {
        var result = await _articleService.CreateAsync(request, GetCurrentUserId());
        if (!result.IsSuccess) return BadRequest(result.Error);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateArticleRequest request)
    {
        if (id != request.Id) return BadRequest("ID mismatch.");
        var result = await _articleService.UpdateAsync(request, GetCurrentUserId());
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/submit-review")]
    public async Task<IActionResult> SubmitForReview(Guid id)
    {
        var result = await _articleService.SubmitForReviewAsync(id, GetCurrentUserId());
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Publish(Guid id)
    {
        var result = await _articleService.PublishAsync(id, GetCurrentUserId());
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }

    [HttpPost("{id:guid}/schedule")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Schedule(Guid id, [FromBody] ScheduleArticleRequest request)
    {
        var result = await _articleService.ScheduleAsync(id, request.PublishAt, GetCurrentUserId());
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }

    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] string reason)
    {
        var result = await _articleService.RejectAsync(id, reason, GetCurrentUserId());
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _articleService.DeleteAsync(id, GetCurrentUserId());
        if (!result.IsSuccess) return BadRequest(result.Error);
        return NoContent();
    }

    private Guid GetCurrentUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsEditor() =>
        User.IsInRole("Editor") && !User.IsInRole("Admin");
}
