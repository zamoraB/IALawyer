namespace AsistenteJuridico.Core.Models;

/// <summary>
/// Contexto completo que se envía al LLM: caso + documentos recuperados.
/// </summary>
public class LegalContext
{
    public string CaseText { get; set; } = string.Empty;
    public QueryAnalysis Analysis { get; set; } = new();
    public List<DocumentContent> Regulations { get; set; } = [];
    public List<DocumentContent> CaseLaw { get; set; } = [];

    public bool HasEvidence => Regulations.Count > 0 || CaseLaw.Count > 0;
}
