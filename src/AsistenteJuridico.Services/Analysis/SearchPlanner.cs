using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;
using AsistenteJuridico.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AsistenteJuridico.Services.Analysis;

/// <summary>
/// Builds a search plan by querying the DB for sources enabled for the detected legal area.
/// </summary>
public class SearchPlanner : ISearchPlanner
{
    private readonly AppDbContext _db;

    public SearchPlanner(AppDbContext db)
    {
        _db = db;
    }

    public async Task<SearchPlan> PlanAsync(QueryAnalysis analysis, CancellationToken cancellationToken = default)
    {
        var legalArea = analysis.LegalArea;

        var sources = await _db.Sources
            .Where(s => s.Enabled && s.Rules.Any(r =>
                r.LegalArea == legalArea || r.LegalArea == "General"))
            .OrderBy(s => s.Priority)
            .Select(s => new PlannedSource
            {
                SourceId   = s.Id,
                Name       = s.Name,
                BaseUrl    = s.Url,
                ParserType = s.ParserType,
                Priority   = s.Priority
            })
            .ToListAsync(cancellationToken);

        // Build search queries: combine keywords into SCIJ-style search strings
        var queries = BuildQueries(analysis);

        return new SearchPlan
        {
            Sources = sources,
            Queries = queries
        };
    }

    private static List<string> BuildQueries(QueryAnalysis analysis)
    {
        var queries = new List<string>();

        // Main query: area + top keywords
        var mainQuery = analysis.LegalArea + " " + string.Join(" ", analysis.Keywords.Take(3));
        queries.Add(mainQuery.Trim());

        // Secondary query: extracted concepts
        if (analysis.Concepts.Any())
        {
            var conceptQuery = string.Join(" ", analysis.Concepts.Take(2));
            if (!string.IsNullOrWhiteSpace(conceptQuery))
                queries.Add(conceptQuery);
        }

        return queries;
    }
}
