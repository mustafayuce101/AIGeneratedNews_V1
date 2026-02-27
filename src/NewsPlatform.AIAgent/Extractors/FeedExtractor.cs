using HtmlAgilityPack;
using System.Net.Http;
using System.ServiceModel.Syndication;
using System.Xml;

namespace NewsPlatform.AIAgent.Extractors;

/// <summary>
/// Extracts article text from RSS/Atom feeds or direct HTML pages.
/// Uses realistic browser headers and cookie handling to fetch content
/// the same way a real user's browser would.
/// </summary>
public class FeedExtractor
{
    private readonly HttpClient _httpClient;

    private static readonly string[] _feedIndicators =
        [".xml", ".rss", "/feed", "/rss", "feed.xml", "rss.xml", "atom.xml", "feeds."];

    private static readonly string[] _userAgents =
    [
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.3 Safari/605.1.15",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:123.0) Gecko/20100101 Firefox/123.0"
    ];

    public FeedExtractor(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Clear();
        var ua = _userAgents[_rng.Next(_userAgents.Length)];
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", ua);
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept",
            "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Language", "en-US,en;q=0.9");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sec-CH-UA", "\"Chromium\";v=\"122\", \"Google Chrome\";v=\"122\", \"Not(A:Brand\";v=\"24\"");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sec-CH-UA-Mobile", "?0");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sec-CH-UA-Platform", "\"macOS\"");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sec-Fetch-Dest", "document");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sec-Fetch-Mode", "navigate");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sec-Fetch-Site", "none");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sec-Fetch-User", "?1");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Upgrade-Insecure-Requests", "1");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Cache-Control", "max-age=0");
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<ExtractedContent?> ExtractAsync(string url, CancellationToken cancellationToken = default)
    {
        if (IsLikelyFeed(url))
        {
            var feedItems = await ExtractFromFeedAsync(url, 1, cancellationToken);
            return feedItems.FirstOrDefault();
        }

        await RandomDelayAsync(cancellationToken);

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        var uri = new Uri(url);
        request.Headers.TryAddWithoutValidation("Referer", $"{uri.Scheme}://{uri.Host}/");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        return ParseHtml(html, url);
    }

    public async Task<IEnumerable<ExtractedContent>> ExtractFromFeedAsync(string feedUrl,
        int maxItems = 5, CancellationToken cancellationToken = default)
    {
        await RandomDelayAsync(cancellationToken);

        using var request = new HttpRequestMessage(HttpMethod.Get, feedUrl);
        request.Headers.TryAddWithoutValidation("Accept",
            "application/rss+xml,application/atom+xml,application/xml,text/xml,*/*;q=0.8");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = XmlReader.Create(stream);
        var feed = SyndicationFeed.Load(reader);

        var results = new List<ExtractedContent>();
        foreach (var item in feed.Items.Take(maxItems))
        {
            var bodyText = string.Empty;
            if (item.Content is TextSyndicationContent content)
                bodyText = content.Text;

            var summary = item.Summary?.Text ?? string.Empty;
            summary = System.Text.RegularExpressions.Regex
                .Replace(summary, "<[^>]+>", " ").Trim();

            results.Add(new ExtractedContent
            {
                Title = item.Title?.Text ?? string.Empty,
                Summary = summary,
                BodyText = bodyText.Length > 0 ? bodyText : summary,
                Url = item.Links.FirstOrDefault()?.Uri?.ToString() ?? feedUrl,
                PublishedAt = item.PublishDate.UtcDateTime
            });
        }

        // If feed items have short body text, try fetching full articles from their URLs
        var enrichedResults = new List<ExtractedContent>();
        foreach (var item in results)
        {
            if (item.BodyText.Length < 200 && item.Url != feedUrl)
            {
                try
                {
                    await RandomDelayAsync(cancellationToken);
                    using var pageRequest = new HttpRequestMessage(HttpMethod.Get, item.Url);
                    var pageUri = new Uri(item.Url);
                    pageRequest.Headers.TryAddWithoutValidation("Referer", $"{pageUri.Scheme}://{pageUri.Host}/");
                    var pageResponse = await _httpClient.SendAsync(pageRequest, cancellationToken);
                    if (pageResponse.IsSuccessStatusCode)
                    {
                        var html = await pageResponse.Content.ReadAsStringAsync(cancellationToken);
                        var parsed = ParseHtml(html, item.Url);
                        enrichedResults.Add(new ExtractedContent
                        {
                            Title = item.Title.Length > 0 ? item.Title : parsed.Title,
                            Summary = item.Summary.Length > 0 ? item.Summary : parsed.Summary,
                            BodyText = parsed.BodyText.Length > item.BodyText.Length ? parsed.BodyText : item.BodyText,
                            Url = item.Url,
                            PublishedAt = item.PublishedAt
                        });
                        continue;
                    }
                }
                catch
                {
                    // Fall back to feed-only content
                }
            }
            enrichedResults.Add(item);
        }
        return enrichedResults;
    }

    private static bool IsLikelyFeed(string url)
    {
        var lower = url.ToLowerInvariant();
        return _feedIndicators.Any(indicator => lower.Contains(indicator));
    }

    private ExtractedContent ParseHtml(string html, string url)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var title = doc.DocumentNode.SelectSingleNode("//title")?.InnerText?.Trim() ?? string.Empty;

        var metaDesc = doc.DocumentNode
            .SelectSingleNode("//meta[@name='description']")?
            .GetAttributeValue("content", string.Empty) ?? string.Empty;

        // Prefer article/main over body
        var contentNode = doc.DocumentNode.SelectSingleNode("//article") ??
                          doc.DocumentNode.SelectSingleNode("//main") ??
                          doc.DocumentNode.SelectSingleNode("//body");

        foreach (var node in (contentNode?.SelectNodes("//script|//style|//nav|//header|//footer") ?? new HtmlNodeCollection(null)))
            node.Remove();

        var textContent = contentNode?.InnerText ?? string.Empty;
        textContent = System.Text.RegularExpressions.Regex
            .Replace(textContent, @"\s+", " ").Trim();

        return new ExtractedContent
        {
            Title = title,
            Summary = metaDesc,
            BodyText = textContent,
            Url = url,
            PublishedAt = DateTime.UtcNow
        };
    }

    private static readonly Random _rng = new();

    private static async Task RandomDelayAsync(CancellationToken cancellationToken)
    {
        // Mimic human browsing pace: 0.5–2 seconds between requests
        var ms = _rng.Next(500, 2000);
        await Task.Delay(ms, cancellationToken);
    }
}

public class ExtractedContent
{
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string BodyText { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public DateTime PublishedAt { get; init; }
}
