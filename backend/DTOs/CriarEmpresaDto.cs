namespace ApplyLog.API.DTOs;
using System.ComponentModel.DataAnnotations;

public class CriarEmpresaDto
{
    [Required]
    [MaxLength(100)]
    public string Nome {get; set; } = string.Empty;

    [MaxLength(500)]
    [Url]
    public string? Site {get; set; }
}