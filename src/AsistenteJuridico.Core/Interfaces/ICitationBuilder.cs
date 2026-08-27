using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Construye las citas jurídicas a partir de los metadatos de los documentos recuperados.
/// La IA nunca genera citas — las recibe.
/// </summary>
public interface ICitationBuilder
{
    List<Citation> Build(List<DocumentContent> documents);
}
