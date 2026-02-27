namespace NewsPlatform.Application.Services;

public interface ISeoAnalysisService
{
    SeoAnalysisResult Analyze(SeoAnalysisInput input);
}

public class SeoAnalysisInput
{
    public string Title { get; init; } = string.Empty;
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }
    public string BodyHtml { get; init; } = string.Empty;
    public string? FocusKeyword { get; init; }
    public string? FeaturedImageAltText { get; init; }
    public string Slug { get; init; } = string.Empty;
}

public class SeoAnalysisResult
{
    public int Score { get; init; }
    public IEnumerable<SeoHint> Hints { get; init; } = Enumerable.Empty<SeoHint>();
    public bool HasCriticalIssues => Hints.Any(h => h.Severity == SeoSeverity.Critical);
}

public class SeoHint
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public SeoSeverity Severity { get; init; }
}

public enum SeoSeverity
{
    Info = 0,
    Warning = 1,
    Critical = 2
}
