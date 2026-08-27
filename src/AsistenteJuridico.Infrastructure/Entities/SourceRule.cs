namespace AsistenteJuridico.Infrastructure.Entities;

public class SourceRule
{
    public Guid Id { get; set; }
    public Guid SourceId { get; set; }
    public string LegalArea { get; set; } = string.Empty;

    public Source Source { get; set; } = null!;
}
