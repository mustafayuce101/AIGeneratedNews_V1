using System.Text.RegularExpressions;
using NewsPlatform.Application.Services;

namespace NewsPlatform.Infrastructure.Services;

/// <summary>
/// Calculates a 0-100 SEO score and produces actionable hints.
/// Called on every article save. Results stored on the entity.
/// </summary>
public class SeoAnalysisService : ISeoAnalysisService
{
    public SeoAnalysisResult Analyze(SeoAnalysisInput input)
    {
        var hints = new List<SeoHint>();
        int score = 0;

        // Title checks (20 pts)
        if (string.IsNullOrWhiteSpace(input.Title))
            hints.Add(new SeoHint { Code = "TITLE_MISSING", Message = "Title is required.", Severity = SeoSeverity.Critical });
        else if (input.Title.Length < 30)
            hints.Add(new SeoHint { Code = "TITLE_SHORT", Message = "Title is too short (< 30 chars). Aim for 50-60.", Severity = SeoSeverity.Warning });
        else if (input.Title.Length > 60)
            hints.Add(new SeoHint { Code = "TITLE_LONG", Message = "Title exceeds 60 characters and may be truncated in SERPs.", Severity = SeoSeverity.Warning });
        else
            score += 20;

        // Meta description (20 pts)
        if (string.IsNullOrWhiteSpace(input.MetaDescription))
            hints.Add(new SeoHint { Code = "META_DESC_MISSING", Message = "Missing meta description.", Severity = SeoSeverity.Critical });
        else if (input.MetaDescription.Length < 70)
            hints.Add(new SeoHint { Code = "META_DESC_SHORT", Message = "Meta description is too short. Aim for 120-155 characters.", Severity = SeoSeverity.Warning });
        else if (input.MetaDescription.Length > 160)
            hints.Add(new SeoHint { Code = "META_DESC_LONG", Message = "Meta description exceeds 160 characters.", Severity = SeoSeverity.Warning });
        else
            score += 20;

        // Heading structure in body HTML (15 pts)
        var h1Count = Regex.Matches(input.BodyHtml, @"<h1[\s>]", RegexOptions.IgnoreCase).Count;
        var h2Count = Regex.Matches(input.BodyHtml, @"<h2[\s>]", RegexOptions.IgnoreCase).Count;
        if (h1Count == 0)
            hints.Add(new SeoHint { Code = "H1_MISSING", Message = "No H1 heading found in content.", Severity = SeoSeverity.Critical });
        else if (h1Count > 1)
            hints.Add(new SeoHint { Code = "H1_MULTIPLE", Message = "Multiple H1 headings found. Use only one H1.", Severity = SeoSeverity.Warning });
        else
            score += 10;

        if (h2Count < 2)
            hints.Add(new SeoHint { Code = "H2_FEW", Message = "Consider adding more H2 subheadings to structure content.", Severity = SeoSeverity.Info });
        else
            score += 5;

        // Content length (15 pts)
        var textContent = Regex.Replace(input.BodyHtml, @"<[^>]+>", " ");
        var wordCount = textContent.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
        if (wordCount < 300)
            hints.Add(new SeoHint { Code = "CONTENT_SHORT", Message = $"Content is too short ({wordCount} words). Aim for at least 600 words.", Severity = SeoSeverity.Warning });
        else if (wordCount >= 600)
            score += 15;
        else
            score += 8;

        // Image alt text (10 pts)
        var imgTags = Regex.Matches(input.BodyHtml, @"<img[^>]*>", RegexOptions.IgnoreCase);
        var imgsWithoutAlt = imgTags.Count(m => !Regex.IsMatch(m.Value, @"alt\s*=\s*[""'][^""']+[""']", RegexOptions.IgnoreCase));
        if (imgTags.Count > 0 && imgsWithoutAlt > 0)
            hints.Add(new SeoHint { Code = "IMG_ALT_MISSING", Message = $"{imgsWithoutAlt} image(s) missing alt text.", Severity = SeoSeverity.Warning });
        else if (imgTags.Count > 0)
            score += 10;
        else
            score += 5; // no images is not a hard failure

        // Featured image alt text (5 pts)
        if (string.IsNullOrWhiteSpace(input.FeaturedImageAltText))
            hints.Add(new SeoHint { Code = "FEATURED_IMG_ALT_MISSING", Message = "Featured image has no alt text.", Severity = SeoSeverity.Warning });
        else
            score += 5;

        // Internal links (5 pts)
        var internalLinks = Regex.Matches(input.BodyHtml, @"<a\s[^>]*href\s*=\s*[""']/[^""']*[""'][^>]*>", RegexOptions.IgnoreCase).Count;
        if (internalLinks == 0)
            hints.Add(new SeoHint { Code = "NO_INTERNAL_LINKS", Message = "No internal links found. Add links to related category pages.", Severity = SeoSeverity.Warning });
        else
            score += 5;

        // Focus keyword presence (10 pts)
        if (!string.IsNullOrWhiteSpace(input.FocusKeyword))
        {
            var kw = Regex.Escape(input.FocusKeyword);
            bool inTitle = Regex.IsMatch(input.Title, kw, RegexOptions.IgnoreCase);
            bool inMeta = Regex.IsMatch(input.MetaDescription ?? "", kw, RegexOptions.IgnoreCase);
            bool inBody = Regex.IsMatch(textContent, kw, RegexOptions.IgnoreCase);
            if (!inTitle) hints.Add(new SeoHint { Code = "KW_NOT_IN_TITLE", Message = "Focus keyword not found in title.", Severity = SeoSeverity.Warning });
            if (!inMeta) hints.Add(new SeoHint { Code = "KW_NOT_IN_META", Message = "Focus keyword not found in meta description.", Severity = SeoSeverity.Info });
            if (inTitle && inBody) score += 10;
        }
        else
        {
            hints.Add(new SeoHint { Code = "NO_FOCUS_KEYWORD", Message = "No focus keyword set.", Severity = SeoSeverity.Info });
            score += 5; // partial credit
        }

        return new SeoAnalysisResult
        {
            Score = Math.Min(100, score),
            Hints = hints
        };
    }
}
