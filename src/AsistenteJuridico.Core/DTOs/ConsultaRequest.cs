using System.ComponentModel.DataAnnotations;

namespace AsistenteJuridico.Core.DTOs;

public class ConsultaRequest
{
    [Required]
    [MinLength(20, ErrorMessage = "Please describe the case in at least 20 characters.")]
    [MaxLength(5000)]
    public string CaseText { get; set; } = string.Empty;
}
