using System.ComponentModel.DataAnnotations;
namespace ApplyLog.API.DTOs;

public abstract class CandidaturaBaseDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O ID da empresa deve ser maior que zero.")]
    public int EmpresaId {get; set; }

    [MaxLength(100, ErrorMessage = "O cargo deve ter no máximo 100 caracteres.")]
    [Required(ErrorMessage = "O cargo é obrigatorio.")]
    public string Cargo {get; set; } = string.Empty;

    [MaxLength(30, ErrorMessage = "Limite de 30 caracteres.")]
    [Required(ErrorMessage = "A modalidade é obrigatoria.")]
    public string Modalidade {get; set; } = string.Empty;

    [MaxLength(30, ErrorMessage = "Limite de 30 caracteres.")]
    [Required(ErrorMessage = "O status é obrigatorio.")]
    public string Status {get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "50000", ErrorMessage = "A remuneração deve estar entre R$ 0 e R$ 50.000.")]
    public decimal? Remuneracao {get; set; }

    [Required(ErrorMessage = "A data da candidatura é obrigatória.")]
    public DateTime? DataCandidatura {get; set; }

    [MaxLength(500, ErrorMessage = "Limite de 500 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida para a vaga.")]
    public string? LinkVaga {get; set; }

    [MaxLength(2000, ErrorMessage = "As observações devem ter no máximo 2000 caracteres.")]
    public string? Observacoes {get; set; }
}