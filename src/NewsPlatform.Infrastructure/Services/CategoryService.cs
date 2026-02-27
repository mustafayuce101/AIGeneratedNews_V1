using NewsPlatform.Application.Common;
using NewsPlatform.Application.DTOs.Category;
using NewsPlatform.Application.Services;
using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Interfaces;

namespace NewsPlatform.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.Categories.GetActiveWithSubcategoriesAsync(cancellationToken);
        return Result<IEnumerable<CategoryDto>>.Success(categories.Select(MapToDto));
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken);
        if (category == null) return Result<CategoryDto>.Failure("Category not found.");
        return Result<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result<CategoryDto>> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetBySlugAsync(slug, cancellationToken);
        if (category == null) return Result<CategoryDto>.Failure("Category not found.");
        return Result<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Categories.ExistsAsync(c => c.Slug == request.Slug, cancellationToken))
            return Result<CategoryDto>.Failure("A category with this slug already exists.");

        var category = Category.Create(request.Name, request.Slug, request.Description, request.ParentCategoryId);
        category.Update(request.Name, request.Slug, request.Description, request.MetaTitle,
            request.MetaDescription, request.SortOrder);

        await _unitOfWork.Categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result<CategoryDto>> UpdateAsync(UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);
        if (category == null) return Result<CategoryDto>.Failure("Category not found.");

        if (category.Slug != request.Slug &&
            await _unitOfWork.Categories.ExistsAsync(c => c.Slug == request.Slug && c.Id != request.Id, cancellationToken))
            return Result<CategoryDto>.Failure("A category with this slug already exists.");

        category.Update(request.Name, request.Slug, request.Description, request.MetaTitle,
            request.MetaDescription, request.SortOrder);
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken);
        if (category == null) return Result.Failure("Category not found.");

        if (await _unitOfWork.Articles.ExistsAsync(a => a.CategoryId == id, cancellationToken))
            return Result.Failure("Cannot delete category with existing articles. Reassign articles first.");

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static CategoryDto MapToDto(Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Slug = c.Slug,
        Description = c.Description,
        MetaTitle = c.MetaTitle,
        MetaDescription = c.MetaDescription,
        ParentCategoryId = c.ParentCategoryId,
        SortOrder = c.SortOrder,
        IsActive = c.IsActive,
        SubCategories = c.SubCategories.Select(MapToDto)
    };
}
