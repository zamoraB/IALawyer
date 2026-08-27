namespace AsistenteJuridico.Services.LLM;

/// <summary>
/// Loads the system prompt from the Prompts project file at startup.
/// Caches it in memory — the file doesn't change at runtime.
/// </summary>
public static class PromptLoader
{
    private static string? _cachedPrompt;

    public static string Load()
    {
        if (_cachedPrompt is not null) return _cachedPrompt;

        // Walk up from the running assembly to find the .md file
        var baseDir = AppContext.BaseDirectory;
        var candidates = new[]
        {
            Path.Combine(baseDir, "Prompts", "legal_assistant.md"),
            Path.Combine(baseDir, "..", "..", "..", "..", "AsistenteJuridico.Prompts", "legal_assistant.md"),
            Path.Combine(baseDir, "..", "..", "..", "..", "..", "AsistenteJuridico.Prompts", "legal_assistant.md")
        };

        foreach (var path in candidates)
        {
            var fullPath = Path.GetFullPath(path);
            if (File.Exists(fullPath))
            {
                _cachedPrompt = File.ReadAllText(fullPath);
                return _cachedPrompt;
            }
        }

        // Fallback: embedded minimal prompt
        _cachedPrompt = """
            Eres un asistente jurídico especializado en derecho costarricense.
            Usa ÚNICAMENTE el contexto proporcionado para responder.
            Nunca inventes leyes, artículos ni resoluciones.
            Si no tienes evidencia suficiente, indícalo explícitamente.
            Termina siempre con: "Esta respuesta no constituye asesoría legal formal."
            """;

        return _cachedPrompt;
    }
}
