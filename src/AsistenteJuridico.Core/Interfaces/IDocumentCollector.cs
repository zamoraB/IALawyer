using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Extrae el contenido de las URLs encontradas. Leer, usar y descartar — nunca persistir.
/// </summary>
public interface IDocumentCollector
{
    Task<List<DocumentContent>> CollectAsync(List<SearchResultItem> items, CancellationToken cancellationToken = default);
}
