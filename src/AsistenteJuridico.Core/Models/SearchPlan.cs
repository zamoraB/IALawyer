namespace AsistenteJuridico.Core.Models;

/// <summary>
/// Plan de búsqueda: qué fuentes consultar y con qué términos.
/// </summary>
public class SearchPlan
{
    public List<PlannedSource> Sources { get; set; } = [];
    public List<string> Queries { get; set; } = [];
}

public class PlannedSource
{
    public Guid SourceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string ParserType { get; set; } = string.Empty;
    public int Priority { get; set; }
}
