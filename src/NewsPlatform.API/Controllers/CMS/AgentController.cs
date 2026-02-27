using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPlatform.Application.Services;
using System.Security.Claims;

namespace NewsPlatform.API.Controllers.CMS;

/// <summary>
/// Triggers the AI news aggregation pipeline.
/// Creates drafts only — never publishes automatically.
/// </summary>
[ApiController]
[Route("api/cms/agent")]
[Authorize(Roles = "Admin")]
public class AgentController : ControllerBase
{
    private readonly IAiAgentService _aiAgentService;

    public AgentController(IAiAgentService aiAgentService) => _aiAgentService = aiAgentService;

    [HttpPost("run")]
    public async Task<IActionResult> Run([FromBody] AiAggregationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _aiAgentService.AggregateAndCreateDraftAsync(request, userId, cancellationToken);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Value);
    }
}
