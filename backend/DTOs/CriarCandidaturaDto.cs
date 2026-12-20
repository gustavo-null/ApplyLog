using System.ComponentModel.DataAnnotations;
namespace ApplyLog.API.DTOs;

public class CriarCandidaturaDto
{
    [Range(1, int.MaxValue)]
    public int EmpresaId {get; set; }

    [MaxLength(100)]
    [Required]
    public string Cargo {get; set; } = string.Empty;

    [MaxLength(30)]
    [Required]
    public string Modalidade {get; set; } = string.Empty;

    [MaxLength(30)]
    [Required]
    public string Status {get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "50000")]
    public decimal? Remuneracao {get; set; }

    [Required]
    public DateTime? DataCandidatura {get; set; }

    [MaxLength(500)]
    [Url]
    public string? LinkVaga {get; set; }

    [MaxLength(2000)]
    public string? Observacoes {get; set; }
}