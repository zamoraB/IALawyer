using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Une la respuesta del LLM con las citas en la respuesta final estructurada.
/// </summary>
public interface IResponseBuilder
{
    LegalResponse Build(string llmAnswer, QueryAnalysis analysis, List<Citation> citations);
}
