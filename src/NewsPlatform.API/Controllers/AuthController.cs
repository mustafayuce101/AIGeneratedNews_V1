using Microsoft.AspNetCore.Mvc;
using NewsPlatform.Application.DTOs.User;
using NewsPlatform.Application.Services;

namespace NewsPlatform.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService) => _userService = userService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _userService.LoginAsync(request);
        if (!result.IsSuccess) return Unauthorized(result.Error);
        return Ok(result.Value);
    }
}
