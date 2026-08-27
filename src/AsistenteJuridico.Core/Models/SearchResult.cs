namespace AsistenteJuridico.Core.Models;

/// <summary>
/// Resultado devuelto por un conector de fuente jurídica.
/// </summary>
public class SearchResult
{
    public string SourceName { get; set; } = string.Empty;
    public List<SearchResultItem> Items { get; set; } = [];
    public bool Succeeded { get; set; } = true;
    public string? ErrorMessage { get; set; }
}

public class SearchResultItem
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    /// <summary>Normativa o Jurisprudencia.</summary>
    public string DocumentType { get; set; } = string.Empty;

    public string? LawName { get; set; }
    public string? ArticleNumber { get; set; }

    /// <summary>Pre-fetched content from the connector (skips DocumentCollector re-download).</summary>
    public string? PreFetchedContent { get; set; }
}
