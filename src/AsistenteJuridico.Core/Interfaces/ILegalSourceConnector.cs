using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Conector a una fuente jurídica externa (SCIJ, Poder Judicial).
/// Si la fuente no responde, devuelve SearchResult con Succeeded=false — nunca lanza excepción al orquestador.
/// </summary>
public interface ILegalSourceConnector
{
    /// <summary>Identificador del parser: debe coincidir con Source.ParserType en BD.</summary>
    string ParserType { get; }

    Task<SearchResult> SearchAsync(string query, CancellationToken cancellationToken = default);
}
