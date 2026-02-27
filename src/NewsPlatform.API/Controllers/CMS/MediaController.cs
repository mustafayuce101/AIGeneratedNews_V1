using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPlatform.Application.Services;
using System.Security.Claims;

namespace NewsPlatform.API.Controllers.CMS;

[ApiController]
[Route("api/cms/media")]
[Authorize]
public class MediaController : ControllerBase
{
    private readonly IMediaService _mediaService;

    public MediaController(IMediaService mediaService) => _mediaService = mediaService;

    [HttpPost("upload")]
    [RequestSizeLimit(50 * 1024 * 1024)] // 50 MB
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file provided.");

        var allowedMimeTypes = new HashSet<string>
        {
            "image/jpeg", "image/png", "image/webp", "image/gif",
            "video/mp4", "video/webm",
            "application/pdf"
        };

        if (!allowedMimeTypes.Contains(file.ContentType))
            return BadRequest($"File type '{file.ContentType}' is not allowed.");

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        using var stream = file.OpenReadStream();

        var result = await _mediaService.UploadAsync(stream, file.FileName,
            file.ContentType, userId);

        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Value);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateMetadata(Guid id, [FromBody] UpdateMediaRequest request)
    {
        var result = await _mediaService.UpdateMetadataAsync(id, request.AltText, request.Caption);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediaService.DeleteAsync(id);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return NoContent();
    }
}

public record UpdateMediaRequest(string? AltText, string? Caption);
