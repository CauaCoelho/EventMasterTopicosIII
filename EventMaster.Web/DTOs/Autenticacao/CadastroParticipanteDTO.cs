
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.Autenticacao;

public class CadastroParticipanteDTO
{
    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Senha { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefone { get; set; }

    [StringLength(14)]
    public string? CPF { get; set; }
}