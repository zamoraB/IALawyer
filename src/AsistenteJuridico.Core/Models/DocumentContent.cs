namespace AsistenteJuridico.Core.Models;

/// <summary>
/// Contenido extraído de una URL. Principio: leer, usar y descartar — nunca persistir.
/// </summary>
public class DocumentContent
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string? LawName { get; set; }
    public string? ArticleNumber { get; set; }
}
