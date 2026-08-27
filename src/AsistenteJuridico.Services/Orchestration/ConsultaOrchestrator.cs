using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;
using AsistenteJuridico.Infrastructure.Data;
using AsistenteJuridico.Infrastructure.Entities;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;

namespace AsistenteJuridico.Services.Orchestration;

/// <summary>
/// Coordinates the full legal analysis pipeline:
/// Analyze → Plan → Search → Collect → Build context → Ask LLM → Cite → Respond → Log
/// </summary>
public class ConsultaOrchestrator
{
    private readonly IQueryAnalyzer _analyzer;
    private readonly ISearchPlanner _planner;
    private readonly IEnumerable<ILegalSourceConnector> _connectors;
    private readonly IDocumentCollector _collector;
    private readonly IContextBuilder _contextBuilder;
    private readonly ILLMProvider _llm;
    private readonly ICitationBuilder _citationBuilder;
    private readonly IResponseBuilder _responseBuilder;
    private readonly AppDbContext _db;
    private readonly ILogger<ConsultaOrchestrator> _logger;

    public ConsultaOrchestrator(
        IQueryAnalyzer analyzer,
        ISearchPlanner planner,
        IEnumerable<ILegalSourceConnector> connectors,
        IDocumentCollector collector,
        IContextBuilder contextBuilder,
        ILLMProvider llm,
        ICitationBuilder citationBuilder,
        IResponseBuilder responseBuilder,
        AppDbContext db,
        ILogger<ConsultaOrchestrator> logger)
    {
        _analyzer       = analyzer;
        _planner        = planner;
        _connectors     = connectors;
        _collector      = collector;
        _contextBuilder = contextBuilder;
        _llm            = llm;
        _citationBuilder = citationBuilder;
        _responseBuilder = responseBuilder;
        _db             = db;
        _logger         = logger;
    }

    public async Task<LegalResponse> ProcessAsync(
        string caseText,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        // 1. Analyze
        var analysis = _analyzer.Analyze(caseText);
        _logger.LogInformation("Legal area detected: {Area}", analysis.LegalArea);

        // 2. Plan
        var plan = await _planner.PlanAsync(analysis, cancellationToken);

        // 3. Search all planned sources (in parallel)
        var connectorMap = _connectors.ToDictionary(c => c.ParserType, StringComparer.OrdinalIgnoreCase);
        var searchTasks  = plan.Sources
            .Where(s => connectorMap.ContainsKey(s.ParserType))
            .SelectMany(s => plan.Queries.Select(q =>
                connectorMap[s.ParserType].SearchAsync(q, cancellationToken)))
            .ToList();

        var searchResults = await Task.WhenAll(searchTasks);

        // 4. Collect all found items into documents
        var allItems = searchResults
            .Where(r => r.Succeeded)
            .SelectMany(r => r.Items)
            .ToList();

        var documents = await _collector.CollectAsync(allItems, cancellationToken);

        // 5. Build context
        var context       = _contextBuilder.Build(caseText, analysis, documents);
        var promptContext = _contextBuilder.ToPromptText(context);

        // 6. Ask LLM
        var llmAnswer = await _llm.AskAsync(caseText, promptContext, cancellationToken);

        // 7. Build citations and final response
        var citations = _citationBuilder.Build(documents);
        var response  = _responseBuilder.Build(llmAnswer, analysis, citations);

        stopwatch.Stop();

        // 8. Log the query (awaited — DbContext is scoped and disposes after the request)
        await LogQueryAsync(caseText, analysis, searchResults, stopwatch.ElapsedMilliseconds, userId);

        return response;
    }

    private async Task LogQueryAsync(
        string caseText,
        QueryAnalysis analysis,
        SearchResult[] searchResults,
        long elapsedMs,
        string userId)
    {
        try
        {
            var sourcesUsed = searchResults
                .Where(r => r.Succeeded && r.Items.Any())
                .Select(r => r.SourceName)
                .Distinct()
                .ToList();

            _db.QueryLogs.Add(new QueryLog
            {
                UserId          = userId,
                CaseText        = caseText.Length > 2000 ? caseText[..2000] : caseText,
                LegalArea       = analysis.LegalArea,
                SourcesUsed     = JsonSerializer.Serialize(sourcesUsed),
                AiModel         = _llm.ModelName,
                ResponseTimeMs  = (int)Math.Min(elapsedMs, int.MaxValue),
                CreatedAt       = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to log query for user {UserId}", userId);
        }
    }
}
