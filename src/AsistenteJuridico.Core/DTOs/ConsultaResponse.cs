using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.DTOs;

public class ConsultaResponse
{
    public string LegalArea { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = [];
    public string Answer { get; set; } = string.Empty;
    public List<CitationDto> Citations { get; set; } = [];
    public bool InsufficientEvidence { get; set; }
    public string Disclaimer { get; set; } = string.Empty;
}

public class CitationDto
{
    public string Law { get; set; } = string.Empty;
    public string? Article { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
