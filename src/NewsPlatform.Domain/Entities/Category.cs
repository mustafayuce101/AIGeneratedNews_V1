namespace NewsPlatform.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? MetaTitle { get; private set; }
    public string? MetaDescription { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Category? ParentCategory { get; private set; }
    public ICollection<Category> SubCategories { get; private set; } = new List<Category>();
    public ICollection<Article> Articles { get; private set; } = new List<Article>();
    public ICollection<NavigationItem> NavigationItems { get; private set; } = new List<NavigationItem>();

    private Category() { }

    public static Category Create(string name, string slug, string? description = null, Guid? parentCategoryId = null)
    {
        return new Category
        {
            Name = name,
            Slug = slug,
            Description = description,
            ParentCategoryId = parentCategoryId
        };
    }

    public void Update(string name, string slug, string? description, string? metaTitle, string? metaDescription, int sortOrder)
    {
        Name = name;
        Slug = slug;
        Description = description;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        SortOrder = sortOrder;
        SetUpdated();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        SetUpdated();
    }
}
