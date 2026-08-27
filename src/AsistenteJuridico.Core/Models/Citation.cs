namespace AsistenteJuridico.Core.Models;

/// <summary>
/// Cita jurídica estructurada. La construye el backend, nunca la IA.
/// </summary>
public class Citation
{
    public string Law { get; set; } = string.Empty;
    public string? Article { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
