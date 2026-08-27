using AngleSharp;
using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;
using Microsoft.Extensions.Logging;

namespace AsistenteJuridico.Services.Connectors;

public class DocumentCollector : IDocumentCollector
{
    private readonly HttpClient _http;
    private readonly ILogger<DocumentCollector> _logger;
    private const int MaxContentLength = 4000; // chars sent to Claude per document

    public DocumentCollector(HttpClient http, ILogger<DocumentCollector> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<List<DocumentContent>> CollectAsync(
        List<SearchResultItem> items,
        CancellationToken cancellationToken = default)
    {
        var tasks = items.Select(item => FetchDocumentAsync(item, cancellationToken));
        var results = await Task.WhenAll(tasks);
        return results.Where(d => d is not null).Cast<DocumentContent>().ToList();
    }

    private async Task<DocumentContent?> FetchDocumentAsync(
        SearchResultItem item,
        CancellationToken cancellationToken)
    {
        try
        {
            // Use pre-fetched content if available (avoids duplicate HTTP request)
            string text;
            if (!string.IsNullOrWhiteSpace(item.PreFetchedContent))
            {
                text = item.PreFetchedContent;
            }
            else
            {
                var html = await _http.GetStringAsync(item.Url, cancellationToken);
                text = await ExtractTextAsync(html, cancellationToken);
            }

            if (string.IsNullOrWhiteSpace(text)) return null;

            return new DocumentContent
            {
                Title        = item.Title,
                Url          = item.Url,
                SourceName   = "SCIJ - Poder Judicial",
                DocumentType = item.DocumentType,
                LawName      = item.LawName,
                ArticleNumber = item.ArticleNumber,
                Content      = text.Length > MaxContentLength
                                   ? text[..MaxContentLength] + "…"
                                   : text
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch document: {Url}", item.Url);
            return null;
        }
    }

    private static async Task<string> ExtractTextAsync(string html, CancellationToken cancellationToken)
    {
        var config  = Configuration.Default;
        var context = BrowsingContext.New(config);
        var doc     = await context.OpenAsync(req => req.Content(html), cancellationToken);

        // Try to find the main content area first
        var main = doc.QuerySelector("main, article, .contenido, #contenido, .document-body, .texto-resolución");
        var source = main ?? doc.Body;

        if (source is null) return string.Empty;

        // Remove scripts, styles, nav, header, footer noise
        foreach (var noise in source.QuerySelectorAll("script,style,nav,header,footer,aside,.menu,.navbar"))
            noise.Remove();

        return source.TextContent
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l.Length > 0)
            .Aggregate((a, b) => a + "\n" + b);
    }
}
