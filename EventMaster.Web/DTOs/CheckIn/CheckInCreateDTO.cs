using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.CheckIn;

public class CheckInCreateDTO
{
    [Range(1, int.MaxValue)]
    public int EventoId { get; set; }

    [Required]
    [RegularExpression(
        "^[a-fA-F0-9]{48}$",
        ErrorMessage = "Código de ingresso inválido.")]
    public string Codigo { get; set; } = string.Empty;
}