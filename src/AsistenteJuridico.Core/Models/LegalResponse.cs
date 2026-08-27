namespace AsistenteJuridico.Core.Models;

/// <summary>
/// Respuesta jurídica final estructurada que recibe el usuario.
/// </summary>
public class LegalResponse
{
    public string LegalArea { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = [];
    public string RawAnswer { get; set; } = string.Empty;
    public List<Citation> Citations { get; set; } = [];
    public bool InsufficientEvidence { get; set; }
    public string Disclaimer { get; set; } =
        "⚠️ Esta respuesta es orientación jurídica basada en fuentes oficiales. No constituye asesoría legal certificada.";
}
