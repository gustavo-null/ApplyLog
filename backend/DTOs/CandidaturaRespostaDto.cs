namespace ApplyLog.API.DTOs;
public class CandidaturaRespostaDto
{
    public int Id {get; set; }
    public int EmpresaId {get; set; }
    public string NomeEmpresa {get; set; } = string.Empty;
    public string Cargo {get; set; } = string.Empty;
    public string Modalidade {get; set; } = string.Empty;
    public string Status {get; set; } = string.Empty;
    public decimal? Remuneracao {get; set; }
    public DateTime DataCandidatura {get; set; }
    public string? LinkVaga {get; set; }
    public string? Observacoes {get; set; }
}