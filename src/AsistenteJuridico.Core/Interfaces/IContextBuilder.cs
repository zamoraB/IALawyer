using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Combina el caso del usuario con los documentos recuperados en un contexto para el LLM.
/// </summary>
public interface IContextBuilder
{
    LegalContext Build(string caseText, QueryAnalysis analysis, List<DocumentContent> documents);

    /// <summary>Serializa el contexto al formato de texto que se envía al LLM.</summary>
    string ToPromptText(LegalContext context);
}
