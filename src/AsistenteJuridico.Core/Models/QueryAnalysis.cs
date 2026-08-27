namespace AsistenteJuridico.Core.Models;

/// <summary>
/// Resultado del análisis de un caso: materia detectada y conceptos clave.
/// Vive solo en memoria durante la request.
/// </summary>
public class QueryAnalysis
{
    public string LegalArea { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = [];
    public List<string> Concepts { get; set; } = [];
}
