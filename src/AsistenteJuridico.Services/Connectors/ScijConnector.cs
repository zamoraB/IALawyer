using AngleSharp;
using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;
using Microsoft.Extensions.Logging;

namespace AsistenteJuridico.Services.Connectors;

/// <summary>
/// Provides legal text from embedded local files (SCIJ is JavaScript-rendered and not scrapable).
/// Falls back to HTTP fetch for URLs that return static HTML.
/// </summary>
public class ScijConnector : ILegalSourceConnector
{
    private readonly HttpClient _http;
    private readonly ILogger<ScijConnector> _logger;

    public string ParserType => "scij";

    // Maps area keywords → (SCIJ URL, law name, local embedded file path)
    private static readonly Dictionary<string, (string Url, string LawName, string? LocalFile)> LawMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["laboral"]        = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=8045",  "Código de Trabajo",       null),
            ["trabajo"]        = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=8045",  "Código de Trabajo",       null),
            ["civil"]          = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=15437", "Código Civil",            null),
            ["familia"]        = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=970",   "Código de Familia",       null),
            ["penal"]          = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=5027",  "Código Penal",            null),
            ["constitucional"] = ("https://pgrweb.go.cr/scij/busqueda/normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=871",   "Constitución Política",   null),
            ["general"]        = ("https://pgrweb.go.cr/scij/busqueda/normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=871",   "Constitución Política",   null),
            // Comercial — uses embedded file because SCIJ is JS-rendered
            ["comercial"]      = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239",  "Código de Comercio",      "LegalTexts/codigo_comercio_titulos_valores.md"),
            ["endoso"]         = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239",  "Código de Comercio",      "LegalTexts/codigo_comercio_titulos_valores.md"),
            ["pagaré"]         = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239",  "Código de Comercio",      "LegalTexts/codigo_comercio_titulos_valores.md"),
            ["tenedor"]        = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239",  "Código de Comercio",      "LegalTexts/codigo_comercio_titulos_valores.md"),
            ["título valor"]   = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239",  "Código de Comercio",      "LegalTexts/codigo_comercio_titulos_valores.md"),
            ["legitimación"]   = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239",  "Código de Comercio",      "LegalTexts/codigo_comercio_titulos_valores.md"),
            ["mercantil"]      = ("https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239",  "Código de Comercio",      "LegalTexts/codigo_comercio_titulos_valores.md"),
        };

    public ScijConnector(HttpClient http, ILogger<ScijConnector> logger)
    {
        _http   = http;
        _logger = logger;
    }

    public async Task<SearchResult> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var entry = DetectLaw(query);
        if (entry is null)
            return new SearchResult { SourceName = "SCIJ - PGR", Items = [], Succeeded = true };

        try
        {
            var content = await GetContentAsync(entry.Value, cancellationToken);

            if (string.IsNullOrWhiteSpace(content))
                return new SearchResult { SourceName = "SCIJ - PGR", Items = [], Succeeded = true };

            return new SearchResult
            {
                SourceName = "SCIJ - PGR",
                Succeeded  = true,
                Items =
                [
                    new SearchResultItem
                    {
                        Title             = entry.Value.LawName,
                        Url               = entry.Value.Url,
                        DocumentType      = "Normativa",
                        LawName           = entry.Value.LawName,
                        PreFetchedContent = content
                    }
                ]
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "ScijConnector failed for query: {Query}", query);
            return new SearchResult { SourceName = "SCIJ - PGR", Items = [], Succeeded = false, ErrorMessage = ex.Message };
        }
    }

    private async Task<string> GetContentAsync(
        (string Url, string LawName, string? LocalFile) entry,
        CancellationToken cancellationToken)
    {
        // Use embedded local file if configured
        if (entry.LocalFile is not null)
        {
            var localContent = LoadLocalFile(entry.LocalFile);
            if (!string.IsNullOrWhiteSpace(localContent))
                return localContent;
        }

        // Fall back to HTTP scraping
        var html = await _http.GetStringAsync(entry.Url, cancellationToken);
        return await ExtractTextAsync(html, cancellationToken);
    }

    private string? LoadLocalFile(string relativePath)
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, relativePath),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "AsistenteJuridico.Prompts", relativePath),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "AsistenteJuridico.Prompts", relativePath),
        };

        foreach (var path in candidates)
        {
            var full = Path.GetFullPath(path);
            _logger.LogInformation("Checking legal text path: {Path} exists={Exists}", full, File.Exists(full));
            if (File.Exists(full))
                return File.ReadAllText(full, System.Text.Encoding.UTF8);
        }

        return null;
    }

    private static (string Url, string LawName, string? LocalFile)? DetectLaw(string query)
    {
        var q = query.ToLower();
        foreach (var (keyword, value) in LawMap)
        {
            if (q.Contains(keyword))
                return value;
        }
        return null;
    }

    private static async Task<string> ExtractTextAsync(string html, CancellationToken ct)
    {
        var config  = Configuration.Default;
        var context = BrowsingContext.New(config);
        var doc     = await context.OpenAsync(req => req.Content(html), ct);

        foreach (var el in doc.QuerySelectorAll("script,style,nav,header,footer,aside,.menu"))
            el.Remove();

        var body = doc.QuerySelector("main, #contenido, .contenido, article, body");
        if (body is null) return string.Empty;

        var text = body.TextContent
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l.Length > 10)
            .Take(150)
            .Aggregate((a, b) => a + "\n" + b);

        return text;
    }
}
