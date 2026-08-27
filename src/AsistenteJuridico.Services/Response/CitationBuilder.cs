using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Services.Response;

/// <summary>
/// Builds structured citations from document metadata.
/// The LLM never generates citations — the backend does, from real source data.
/// </summary>
public class CitationBuilder : ICitationBuilder
{
    public List<Citation> Build(List<DocumentContent> documents)
    {
        return documents
            .Where(d => !string.IsNullOrWhiteSpace(d.Url))
            .Select(d => new Citation
            {
                Law        = d.LawName ?? d.Title,
                Article    = d.ArticleNumber?.ToString(),
                SourceName = d.SourceName,
                Url        = d.Url
            })
            .DistinctBy(c => c.Url)
            .ToList();
    }
}
