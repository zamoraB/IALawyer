using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Services.Analysis;

/// <summary>
/// Detects legal area and extracts keywords from the user's case text.
/// Pure in-memory, no external calls — fast and synchronous.
/// </summary>
public class QueryAnalyzer : IQueryAnalyzer
{
    // Keywords mapped to Costa Rican legal areas
    private static readonly Dictionary<string, string[]> AreaKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Laboral"] = [
            "despido", "dismiss", "salario", "salary", "contrato de trabajo", "employment contract",
            "horas extra", "overtime", "cesantía", "severance", "vacaciones", "preaviso", "notice",
            "trabajador", "worker", "patrono", "employer", "jornada", "aguinaldo", "sindicato", "union"
        ],
        ["Familia"] = [
            "divorcio", "divorce", "pensión alimentaria", "alimony", "child support", "custodia", "custody",
            "matrimonio", "marriage", "patria potestad", "adopción", "adoption", "separación", "separation",
            "régimen de visitas", "visitation", "filiación", "patrimonio familiar"
        ],
        ["Penal"] = [
            "delito", "crime", "robo", "theft", "hurto", "estafa", "fraud", "homicidio", "homicide",
            "lesiones", "assault", "acusado", "defendant", "víctima", "victim", "pena", "sentence",
            "prisión", "prison", "detención", "arrest", "flagrancia", "imputado", "fiscalía"
        ],
        ["Constitucional"] = [
            "recurso de amparo", "amparo", "habeas corpus", "derechos fundamentales", "fundamental rights",
            "sala cuarta", "sala iv", "inconstitucionalidad", "unconstitutional", "libertad de expresión",
            "derecho a la salud", "derecho a la educación", "derecho al trabajo"
        ],
        ["Comercial"] = [
            "sociedad", "company", "empresa", "business", "contrato comercial", "commercial contract",
            "deuda", "debt", "cobro", "collection", "quiebra", "bankruptcy", "concurso de acreedores",
            "cheque", "pagaré", "letra de cambio", "bill of exchange", "mercantil", "accionista",
            "endoso", "endoso en blanco", "tenedor", "título valor", "títulos valores", "legitimación",
            "portador", "vencimiento", "cambiario", "avalista", "aval", "librador", "librado",
            "protestos", "factura", "warrant", "bono", "acción", "fideicomiso", "concesión"
        ],
        ["Civil"] = [
            "contrato", "contract", "daños y perjuicios", "damages", "responsabilidad civil", "liability",
            "propiedad", "property", "posesión", "possession", "usucapión", "prescripción", "prescription",
            "obligación", "obligation", "incumplimiento", "breach", "nulidad", "nullity", "herencia", "inheritance"
        ]
    };

    public QueryAnalysis Analyze(string caseText)
    {
        var legalArea = DetectLegalArea(caseText);
        var keywords  = ExtractKeywords(caseText, legalArea);
        var concepts  = ExtractConcepts(caseText);

        return new QueryAnalysis
        {
            LegalArea = legalArea,
            Keywords  = keywords,
            Concepts  = concepts
        };
    }

    private static string DetectLegalArea(string text)
    {
        var scores = new Dictionary<string, int>();

        foreach (var (area, keywords) in AreaKeywords)
        {
            var score = keywords.Count(kw =>
                text.Contains(kw, StringComparison.OrdinalIgnoreCase));
            if (score > 0) scores[area] = score;
        }

        return scores.Count > 0
            ? scores.OrderByDescending(kvp => kvp.Value).First().Key
            : "General";
    }

    private static List<string> ExtractKeywords(string text, string legalArea)
    {
        var words = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Add matched keywords from the detected area
        if (AreaKeywords.TryGetValue(legalArea, out var areaKws))
        {
            foreach (var kw in areaKws)
            {
                if (text.Contains(kw, StringComparison.OrdinalIgnoreCase))
                    words.Add(kw);
            }
        }

        // Add significant words (length > 5, not stopwords)
        var stopwords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "que", "para", "con", "una", "por", "como", "pero", "sobre",
            "desde", "hasta", "cuando", "donde", "tiene", "este", "esta"
        };

        foreach (var word in text.Split([' ', ',', '.', ';', ':', '(', ')'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (word.Length > 5 && !stopwords.Contains(word))
                words.Add(word.ToLower());
        }

        return words.Take(10).ToList();
    }

    private static List<string> ExtractConcepts(string text)
    {
        // Extract noun phrases that look like legal concepts (capitalized sequences)
        var concepts = new List<string>();
        var words    = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < words.Length - 1; i++)
        {
            var w1 = words[i].Trim(',', '.', ';');
            var w2 = words[i + 1].Trim(',', '.', ';');

            if (w1.Length > 3 && w2.Length > 3 &&
                char.IsUpper(w1[0]) && char.IsUpper(w2[0]))
            {
                var phrase = $"{w1} {w2}".ToLower();
                if (!concepts.Contains(phrase))
                    concepts.Add(phrase);
            }
        }

        return concepts.Take(5).ToList();
    }
}
