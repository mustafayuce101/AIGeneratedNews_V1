using Microsoft.AspNetCore.Mvc;
using NewsPlatform.Application.Services;

namespace NewsPlatform.API.Controllers.Public;

[ApiController]
[Route("api/v1/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService) => _categoryService = categoryService;

    [HttpGet]
    [ResponseCache(Duration = 600)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllAsync();
        return Ok(result.Value);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var result = await _categoryService.GetBySlugAsync(slug);
        if (!result.IsSuccess) return NotFound();
        return Ok(result.Value);
    }
}
