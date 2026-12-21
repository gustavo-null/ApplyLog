namespace ApplyLog.API.DTOs;
using System.ComponentModel.DataAnnotations;

public abstract class EmpresaBaseDto
{
    [Required(ErrorMessage = "O nome da empresa é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome {get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "O site deve ter no máximo 500 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida.")]
    public string? Site {get; set; }
}