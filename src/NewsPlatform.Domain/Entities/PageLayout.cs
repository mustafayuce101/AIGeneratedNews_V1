using NewsPlatform.Domain.Enums;

namespace NewsPlatform.Domain.Entities;

public class PageLayout : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public bool IsHomePage { get; private set; }
    public bool IsActive { get; private set; } = true;
    public Guid CreatedByUserId { get; private set; }

    public ICollection<ContentBlock> Blocks { get; private set; } = new List<ContentBlock>();

    private PageLayout() { }

    public static PageLayout Create(string name, string slug, Guid createdByUserId, bool isHomePage = false)
    {
        return new PageLayout
        {
            Name = name,
            Slug = slug,
            CreatedByUserId = createdByUserId,
            IsHomePage = isHomePage
        };
    }

    public void Update(string name, string slug, bool isActive)
    {
        Name = name;
        Slug = slug;
        IsActive = isActive;
        SetUpdated();
    }
}

public class ContentBlock : BaseEntity
{
    public Guid PageLayoutId { get; private set; }
    public BlockType BlockType { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsVisible { get; private set; } = true;

    // JSON configuration for each block type (flexible schema)
    public string ConfigJson { get; private set; } = "{}";

    public PageLayout? PageLayout { get; private set; }

    private ContentBlock() { }

    public static ContentBlock Create(Guid pageLayoutId, BlockType blockType, int sortOrder, string configJson)
    {
        return new ContentBlock
        {
            PageLayoutId = pageLayoutId,
            BlockType = blockType,
            SortOrder = sortOrder,
            ConfigJson = configJson
        };
    }

    public void UpdateConfig(string configJson, int sortOrder, bool isVisible)
    {
        ConfigJson = configJson;
        SortOrder = sortOrder;
        IsVisible = isVisible;
        SetUpdated();
    }
}
