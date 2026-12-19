namespace ApplyLog.API.Modelos;
using System.ComponentModel.DataAnnotations;

public class Empresa
{
    public int Id  {get; set; }
    [MaxLength(100)]
    public string Nome {get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Site {get; set; }
    
    public List<Candidatura> Candidaturas {get; set; } = new();
}