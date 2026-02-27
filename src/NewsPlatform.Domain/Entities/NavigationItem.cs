namespace NewsPlatform.Domain.Entities;

public class NavigationItem : BaseEntity
{
    public string Label { get; private set; } = string.Empty;
    public string? Url { get; private set; }
    public Guid? CategoryId { get; private set; }
    public Guid? ParentItemId { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? CssClass { get; private set; }
    public bool OpenInNewTab { get; private set; }

    public Category? Category { get; private set; }
    public NavigationItem? ParentItem { get; private set; }
    public ICollection<NavigationItem> Children { get; private set; } = new List<NavigationItem>();

    private NavigationItem() { }

    public static NavigationItem Create(string label, string? url, Guid? categoryId,
        Guid? parentItemId, int sortOrder)
    {
        return new NavigationItem
        {
            Label = label,
            Url = url,
            CategoryId = categoryId,
            ParentItemId = parentItemId,
            SortOrder = sortOrder
        };
    }

    public void Update(string label, string? url, int sortOrder, bool isActive,
        string? cssClass, bool openInNewTab)
    {
        Label = label;
        Url = url;
        SortOrder = sortOrder;
        IsActive = isActive;
        CssClass = cssClass;
        OpenInNewTab = openInNewTab;
        SetUpdated();
    }
}
