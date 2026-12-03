using EventMaster.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class Pagamento
{
    private Pagamento() { }

    public int Id { get; private set; }

    public int InscricaoId { get; private set; }
    public Inscricao Inscricao { get; private set; } = null!;

    public decimal Valor { get; private set; }

    [Required]
    [StringLength(40)]
    public string MetodoPagamento { get; private set; } = string.Empty;

    public StatusPagamento Status { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public DateTime? DataPagamento { get; private set; }

    public static Pagamento Criar(
        int inscricaoId,
        decimal valor,
        string metodoPagamento)
    {
        if (inscricaoId <= 0)
            throw new ArgumentException("Inscrição inválida.");

        if (valor <= 0)
            throw new ArgumentException("O valor deve ser maior que zero.");

        if (string.IsNullOrWhiteSpace(metodoPagamento) ||
            metodoPagamento.Trim().Length > 40)
            throw new ArgumentException("Método de pagamento inválido.");

        return new Pagamento
        {
            InscricaoId = inscricaoId,
            Valor = valor,
            MetodoPagamento = metodoPagamento.Trim(),
            Status = StatusPagamento.Pendente,
            DataCriacao = DateTime.UtcNow
        };
    }

    public void Aprovar()
    {
        if (Status != StatusPagamento.Pendente)
            throw new InvalidOperationException(
                "Somente pagamentos pendentes podem ser aprovados.");

        Status = StatusPagamento.Aprovado;
        DataPagamento = DateTime.UtcNow;
    }

    public void Recusar()
    {
        if (Status != StatusPagamento.Pendente)
            throw new InvalidOperationException(
                "Somente pagamentos pendentes podem ser recusados.");

        Status = StatusPagamento.Recusado;
    }

    public void Estornar()
    {
        if (Status != StatusPagamento.Aprovado)
            throw new InvalidOperationException(
                "Somente pagamentos aprovados podem ser estornados.");

        Status = StatusPagamento.Estornado;
    }
}