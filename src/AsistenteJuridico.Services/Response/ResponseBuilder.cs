using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Core.Models;

namespace AsistenteJuridico.Services.Response;

public class ResponseBuilder : IResponseBuilder
{
    private const string Disclaimer =
        "Esta respuesta no constituye asesoría legal formal. Consulte a un abogado habilitado para su caso específico.";

    public LegalResponse Build(string llmAnswer, QueryAnalysis analysis, List<Citation> citations)
    {
        var insufficient = llmAnswer.Contains("No se encontró información suficiente",
                               StringComparison.OrdinalIgnoreCase)
                           || llmAnswer.Contains("evidencia insuficiente",
                               StringComparison.OrdinalIgnoreCase);

        return new LegalResponse
        {
            LegalArea           = analysis.LegalArea,
            Keywords            = analysis.Keywords,
            RawAnswer           = llmAnswer,
            Citations           = citations,
            InsufficientEvidence = insufficient,
            Disclaimer          = Disclaimer
        };
    }
}
