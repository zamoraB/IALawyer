namespace AsistenteJuridico.Core.Interfaces;

/// <summary>
/// Proveedor de IA intercambiable (Claude, OpenAI, Gemini) sin modificar el resto del sistema.
/// </summary>
public interface ILLMProvider
{
    string ModelName { get; }

    Task<string> AskAsync(string caseText, string context, CancellationToken cancellationToken = default);
}
