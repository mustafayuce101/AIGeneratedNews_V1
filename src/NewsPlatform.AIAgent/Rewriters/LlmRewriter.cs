using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace NewsPlatform.AIAgent.Rewriters;

/// <summary>
/// Uses an LLM API to synthesize multiple source extracts into an original article draft.
/// The prompt enforces editorial style and flags uncertainty explicitly.
/// </summary>
public class LlmRewriter
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public LlmRewriter(HttpClient httpClient, string apiKey, string model = "gpt-4o-mini")
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<RewriteResult> RewriteAsync(RewriteRequest request,
        CancellationToken cancellationToken = default)
    {
        var sourcesText = string.Join("\n\n---\n\n",
            request.Sources.Select((s, i) =>
                $"Source {i + 1}: {s.Url}\nTitle: {s.Title}\n{s.BodyText[..Math.Min(s.BodyText.Length, 2000)]}"));

        var systemPrompt = """
            You are a professional news editor. Your task is to synthesize multiple news sources
            into a single original article. Rules:
            1. Do NOT copy-paste from sources. Write in your own editorial voice.
            2. Combine facts from multiple sources for a comprehensive view.
            3. Flag any uncertainty or conflicting information with [UNVERIFIED: ...].
            4. Structure: headline, lead paragraph, body with subheadings, conclusion.
            5. Use plain factual language. No sensationalism.
            6. Return JSON with fields: title, bodyHtml, summary, uncertaintyFlags, suggestedSlug, suggestedTags.
            """;

        var userPrompt = $"""
            Topic: {request.TopicHint ?? "synthesize from sources below"}
            Editorial style: {request.EditorialStyle ?? "neutral, informative"}

            Sources:
            {sourcesText}

            Write an original news article synthesizing the above. Return valid JSON only.
            """;

        var payload = new
        {
            model = _model,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.3,
            response_format = new { type = "json_object" }
        };

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

        // Retry up to 4 times with exponential backoff for rate-limit (429) responses
        HttpResponseMessage response = null!;
        for (var attempt = 0; attempt < 4; attempt++)
        {
            response = await _httpClient.PostAsJsonAsync(
                "https://api.openai.com/v1/chat/completions", payload, cancellationToken);
            if ((int)response.StatusCode != 429) break;
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            // Parse Retry-After header if present, otherwise exponential backoff
            var retryAfter = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(Math.Pow(2, attempt + 2));
            await Task.Delay(retryAfter, cancellationToken);
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"OpenAI {(int)response.StatusCode}: {errorBody}");
        }
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var parsed = JsonDocument.Parse(json);
        var content = parsed.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "{}";

        return ParseLlmResponse(content, request.Sources);
    }

    private static RewriteResult ParseLlmResponse(string content, IEnumerable<ExtractedContent> sources)
    {
        try
        {
            var doc = JsonDocument.Parse(content);
            return new RewriteResult
            {
                Title = doc.RootElement.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "",
                BodyHtml = doc.RootElement.TryGetProperty("bodyHtml", out var b) ? b.GetString() ?? "" : "",
                Summary = doc.RootElement.TryGetProperty("summary", out var s) ? s.GetString() ?? "" : "",
                UncertaintyFlags = doc.RootElement.TryGetProperty("uncertaintyFlags", out var u) ? u.GetString() : null,
                SuggestedSlug = doc.RootElement.TryGetProperty("suggestedSlug", out var sl) ? sl.GetString() ?? "" : "",
                SuggestedTags = doc.RootElement.TryGetProperty("suggestedTags", out var tags)
                    ? tags.EnumerateArray().Select(x => x.GetString() ?? "").ToList()
                    : new List<string>(),
                SourceReferences = string.Join(", ", sources.Select(s => s.Url))
            };
        }
        catch
        {
            return new RewriteResult
            {
                Title = "Draft (AI)",
                BodyHtml = content,
                Summary = "AI-generated draft pending review.",
                SourceReferences = string.Join(", ", sources.Select(s => s.Url))
            };
        }
    }
}

public class RewriteRequest
{
    public IEnumerable<ExtractedContent> Sources { get; init; } = Enumerable.Empty<ExtractedContent>();
    public string? TopicHint { get; init; }
    public string? EditorialStyle { get; init; }
}

public class RewriteResult
{
    public string Title { get; init; } = string.Empty;
    public string BodyHtml { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string? UncertaintyFlags { get; init; }
    public string SuggestedSlug { get; init; } = string.Empty;
    public IList<string> SuggestedTags { get; init; } = new List<string>();
    public string SourceReferences { get; init; } = string.Empty;
}

// Forward reference for use in LlmRewriter
public class ExtractedContent
{
    public string Title { get; init; } = string.Empty;
    public string BodyText { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
}
