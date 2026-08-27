using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Decide qué fuentes consultar según la materia detectada (consulta SourceRules en BD).
/// </summary>
public interface ISearchPlanner
{
    Task<SearchPlan> PlanAsync(QueryAnalysis analysis, CancellationToken cancellationToken = default);
}
