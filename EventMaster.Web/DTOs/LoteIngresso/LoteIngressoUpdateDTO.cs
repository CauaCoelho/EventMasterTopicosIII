using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.LoteIngresso;

public class LoteIngressoUpdateDTO
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal Preco { get; set; }

    [Range(1, 100000)]
    public int QuantidadeDisponivel { get; set; }

    [Required]
    public DateTime DataInicio { get; set; }

    [Required]
    public DateTime DataFim { get; set; }
}