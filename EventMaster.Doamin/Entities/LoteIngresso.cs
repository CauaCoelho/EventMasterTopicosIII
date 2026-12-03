using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class LoteIngresso
{
    private LoteIngresso() { }

    public int Id { get; private set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Nome { get; private set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal Preco { get; private set; }

    [Range(1, 100000)]
    public int QuantidadeDisponivel { get; private set; }

    public int QuantidadeVendida { get; private set; }

    public DateTime DataInicio { get; private set; }

    public DateTime DataFim { get; private set; }

    public bool Ativo { get; private set; }

    public int EventoId { get; private set; }

    public Evento Evento { get; private set; } = null!;

    public ICollection<Inscricao> Inscricoes { get; private set; }
        = new List<Inscricao>();

    public int QuantidadeRestante =>
        QuantidadeDisponivel - QuantidadeVendida;

    public static LoteIngresso Criar(
        string nome,
        decimal preco,
        int quantidadeDisponivel,
        DateTime dataInicio,
        DateTime dataFim,
        int eventoId)
    {
        Validar(
            nome,
            preco,
            quantidadeDisponivel,
            dataInicio,
            dataFim,
            eventoId);

        return new LoteIngresso
        {
            Nome = nome.Trim(),
            Preco = preco,
            QuantidadeDisponivel = quantidadeDisponivel,
            QuantidadeVendida = 0,
            DataInicio = dataInicio,
            DataFim = dataFim,
            EventoId = eventoId,
            Ativo = true
        };
    }

    public void Atualizar(
        string nome,
        decimal preco,
        int quantidadeDisponivel,
        DateTime dataInicio,
        DateTime dataFim)
    {
        if (!Ativo)
            throw new InvalidOperationException(
                "Não é possível editar um lote inativo.");

        Validar(
            nome,
            preco,
            quantidadeDisponivel,
            dataInicio,
            dataFim,
            EventoId);

        if (quantidadeDisponivel < QuantidadeVendida)
            throw new InvalidOperationException(
                "A quantidade não pode ser inferior à quantidade vendida.");

        if (QuantidadeVendida > 0 && preco != Preco)
            throw new InvalidOperationException(
                "Não é possível alterar o preço de um lote com vendas.");

        Nome = nome.Trim();
        Preco = preco;
        QuantidadeDisponivel = quantidadeDisponivel;
        DataInicio = dataInicio;
        DataFim = dataFim;
    }

    public void RegistrarVenda()
    {
        if (!Ativo)
            throw new InvalidOperationException(
                "Lote inativo.");

        if (DateTime.Now < DataInicio ||
            DateTime.Now > DataFim)
        {
            throw new InvalidOperationException(
                "Lote fora do período de disponibilidade.");
        }

        if (QuantidadeRestante <= 0)
            throw new InvalidOperationException(
                "Não existem ingressos disponíveis neste lote.");

        QuantidadeVendida++;
    }

    public void CancelarVenda()
    {
        if (QuantidadeVendida <= 0)
            throw new InvalidOperationException(
                "Não existem vendas para cancelar.");

        QuantidadeVendida--;
    }

    public void Desativar()
    {
        Ativo = false;
    }

    private static void Validar(
        string nome,
        decimal preco,
        int quantidade,
        DateTime inicio,
        DateTime fim,
        int eventoId)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            nome.Trim().Length < 3 ||
            nome.Trim().Length > 100)
        {
            throw new ArgumentException(
                "Nome do lote inválido.");
        }

        if (preco < 0 || preco > 1000000 ||
            decimal.Round(preco, 2) != preco)
        {
            throw new ArgumentException(
                "Preço inválido.");
        }

        if (quantidade <= 0 || quantidade > 100000)
            throw new ArgumentException(
                "Quantidade inválida.");

        if (inicio >= fim)
            throw new ArgumentException(
                "A data inicial deve ser anterior à final.");

        if (eventoId <= 0)
            throw new ArgumentException(
                "Evento inválido.");
    }
}