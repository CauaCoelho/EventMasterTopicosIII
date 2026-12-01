
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class LocalEvento
{
    public int Id { get; private set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; private set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Logradouro { get; private set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Numero { get; private set; } = string.Empty;

    [MaxLength(100)]
    public string? Complemento { get; private set; }

    [Required]
    [MaxLength(80)]
    public string Bairro { get; private set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Cidade { get; private set; } = string.Empty;

    [Required]
    [MaxLength(2)]
    public string Estado { get; private set; } = string.Empty;

    [Required]
    [MaxLength(9)]
    public string CEP { get; private set; } = string.Empty;

    [Range(1, 100000)]
    public int Capacidade { get; private set; }

    public ICollection<Evento> Eventos { get; private set; }
        = new List<Evento>();

    private LocalEvento() { }

    public static LocalEvento Criar(
        string nome,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string estado,
        string cep,
        int capacidade)
    {
        Validar(
            nome,
            logradouro,
            numero,
            bairro,
            cidade,
            estado,
            cep,
            capacidade);

        return new LocalEvento
        {
            Nome = nome.Trim(),
            Logradouro = logradouro.Trim(),
            Numero = numero.Trim(),
            Complemento = complemento?.Trim(),
            Bairro = bairro.Trim(),
            Cidade = cidade.Trim(),
            Estado = estado.Trim().ToUpperInvariant(),
            CEP = cep.Trim(),
            Capacidade = capacidade
        };
    }

    public void Atualizar(
        string nome,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string estado,
        string cep,
        int capacidade)
    {
        Validar(
            nome,
            logradouro,
            numero,
            bairro,
            cidade,
            estado,
            cep,
            capacidade);

        Nome = nome.Trim();
        Logradouro = logradouro.Trim();
        Numero = numero.Trim();
        Complemento = complemento?.Trim();
        Bairro = bairro.Trim();
        Cidade = cidade.Trim();
        Estado = estado.Trim().ToUpperInvariant();
        CEP = cep.Trim();
        Capacidade = capacidade;
    }

    private static void Validar(
        string nome,
        string logradouro,
        string numero,
        string bairro,
        string cidade,
        string estado,
        string cep,
        int capacidade)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(logradouro) ||
            string.IsNullOrWhiteSpace(numero) ||
            string.IsNullOrWhiteSpace(bairro) ||
            string.IsNullOrWhiteSpace(cidade) ||
            string.IsNullOrWhiteSpace(estado) ||
            string.IsNullOrWhiteSpace(cep))
        {
            throw new ArgumentException(
                "Preencha todos os campos obrigatórios do endereço.");
        }

        if (estado.Trim().Length != 2)
            throw new ArgumentException("Informe a UF com 2 caracteres.");

        if (capacidade < 1 || capacidade > 100000)
            throw new ArgumentException("Capacidade inválida.");
    }
}
