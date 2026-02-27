using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPlatform.Infrastructure.BackgroundJobs;

namespace NewsPlatform.API.Controllers.CMS;

/// <summary>
/// Admin-only endpoint to inspect background job queue health.
/// </summary>
[ApiController]
[Route("api/cms/queue")]
[Authorize(Roles = "Admin")]
public class JobQueueController : ControllerBase
{
    private readonly IBackgroundJobQueue _queue;

    public JobQueueController(IBackgroundJobQueue queue) => _queue = queue;

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            PendingJobs = _queue.Count,
            Status = "Running"
        });
    }
}
