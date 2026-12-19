using System.ComponentModel.DataAnnotations;
namespace ApplyLog.API.Modelos;
public class Candidatura
{
    public int Id {get; set; }
    public int EmpresaId {get; set; }

    [MaxLength(100)]
    public string Cargo {get; set; } = string.Empty;

    [MaxLength(30)]
    public string Modalidade {get; set;} = string.Empty;

    [MaxLength(30)]
    public string Status {get; set; } = string.Empty;

    public decimal? Remuneracao {get; set; }

    public DateTime DataCandidatura {get; set; }

    [MaxLength(500)]
    public string? LinkVaga {get; set; }

    [MaxLength(2000)]
    public string? Observacoes {get; set; }

    public Empresa? Empresa {get; set; }
}