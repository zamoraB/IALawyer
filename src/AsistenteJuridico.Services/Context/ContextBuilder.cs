using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Services.Context;

/// <summary>
/// Separates retrieved documents into normativa vs. jurisprudencia and
/// serializes them into the structured prompt text sent to Claude.
/// </summary>
public class ContextBuilder : IContextBuilder
{
    private static readonly HashSet<string> CaseLawTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Resolución", "Sentencia", "Voto", "Jurisprudencia"
    };

    public LegalContext Build(string caseText, QueryAnalysis analysis, List<DocumentContent> documents)
    {
        var regulations = documents
            .Where(d => !CaseLawTypes.Contains(d.DocumentType ?? string.Empty))
            .ToList();

        var caseLaw = documents
            .Where(d => CaseLawTypes.Contains(d.DocumentType ?? string.Empty))
            .ToList();

        return new LegalContext
        {
            CaseText    = caseText,
            Analysis    = analysis,
            Regulations = regulations,
            CaseLaw     = caseLaw
        };
    }

    public string ToPromptText(LegalContext context)
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("=== CONTEXTO JURÍDICO RECUPERADO ===");
        sb.AppendLine($"Área: {context.Analysis.LegalArea}");
        sb.AppendLine($"Palabras clave: {string.Join(", ", context.Analysis.Keywords)}");
        sb.AppendLine();

        if (context.Regulations.Any())
        {
            sb.AppendLine("--- NORMATIVA ---");
            foreach (var doc in context.Regulations)
            {
                sb.AppendLine($"[{doc.DocumentType}] {doc.Title}");
                if (!string.IsNullOrWhiteSpace(doc.LawName))
                    sb.AppendLine($"Ley: {doc.LawName}" +
                                  (doc.ArticleNumber is not null ? $", Artículo {doc.ArticleNumber}" : string.Empty));
                sb.AppendLine($"Fuente: {doc.Url}");
                sb.AppendLine(doc.Content);
                sb.AppendLine();
            }
        }

        if (context.CaseLaw.Any())
        {
            sb.AppendLine("--- JURISPRUDENCIA ---");
            foreach (var doc in context.CaseLaw)
            {
                sb.AppendLine($"[{doc.DocumentType}] {doc.Title}");
                sb.AppendLine($"Fuente: {doc.Url}");
                sb.AppendLine(doc.Content);
                sb.AppendLine();
            }
        }

        if (!context.HasEvidence)
            sb.AppendLine("[AVISO: No se encontraron documentos relevantes. Responde solo con conocimiento general verificable.]");

        return sb.ToString();
    }
}
