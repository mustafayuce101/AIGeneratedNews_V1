namespace NewsPlatform.Domain.Entities;

public class SiteSetting : BaseEntity
{
    public string Key { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private SiteSetting() { }

    public static SiteSetting Create(string key, string value, string? description = null)
    {
        return new SiteSetting { Key = key, Value = value, Description = description };
    }

    public void SetValue(string value)
    {
        Value = value;
        SetUpdated();
    }
}
