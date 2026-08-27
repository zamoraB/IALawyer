namespace AsistenteJuridico.Infrastructure.Entities;

public class Source
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public int Priority { get; set; } = 1;
    public string ParserType { get; set; } = string.Empty;

    public ICollection<SourceRule> Rules { get; set; } = new List<SourceRule>();
}
