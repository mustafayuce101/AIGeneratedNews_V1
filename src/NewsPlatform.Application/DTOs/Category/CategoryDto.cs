namespace NewsPlatform.Application.DTOs.Category;

public class CategoryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }
    public Guid? ParentCategoryId { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
    public IEnumerable<CategoryDto> SubCategories { get; init; } = Enumerable.Empty<CategoryDto>();
}

public class CreateCategoryRequest
{
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }
    public Guid? ParentCategoryId { get; init; }
    public int SortOrder { get; init; }
}

public class UpdateCategoryRequest : CreateCategoryRequest
{
    public Guid Id { get; init; }
}
