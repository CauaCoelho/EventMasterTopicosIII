namespace EventMaster.Web.DTOs.LoteIngresso;

public class LoteIngressoResponseDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeDisponivel { get; set; }
    public int QuantidadeVendida { get; set; }
    public int QuantidadeRestante { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public bool Ativo { get; set; }
    public bool DisponivelParaVenda { get; set; }
    public int EventoId { get; set; }
}