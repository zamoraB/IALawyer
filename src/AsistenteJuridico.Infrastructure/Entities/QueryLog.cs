namespace AsistenteJuridico.Infrastructure.Entities;

public class QueryLog
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string CaseText { get; set; } = string.Empty;
    public string? LegalArea { get; set; }
    public string? SourcesUsed { get; set; }
    public string? AiModel { get; set; }
    public int ResponseTimeMs { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
