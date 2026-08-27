using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Analiza el caso en lenguaje natural y detecta materia, keywords y conceptos.
/// </summary>
public interface IQueryAnalyzer
{
    QueryAnalysis Analyze(string caseText);
}
