
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class Participante
{
    private Participante() { }

    public int Id { get; private set; }

    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string Nome { get; private set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; private set; } = string.Empty;

    [StringLength(20)]
    public string? Telefone { get; private set; }

    [StringLength(14)]
    public string? CPF { get; private set; }

    public ICollection<Inscricao> Inscricoes { get; private set; }
        = new List<Inscricao>();

    public static Participante Criar(
        string nome,
        string email,
        string? telefone,
        string? cpf)
    {
        Validar(nome, email);

        return new Participante
        {
            Nome = nome.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Telefone = telefone?.Trim(),
            CPF = string.IsNullOrWhiteSpace(cpf)
                ? null
                : cpf.Trim()
        };
    }

    public void Atualizar(
        string nome,
        string email,
        string? telefone,
        string? cpf)
    {
        Validar(nome, email);

        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        Telefone = telefone?.Trim();
        CPF = string.IsNullOrWhiteSpace(cpf)
            ? null
            : cpf.Trim();
    }

    private static void Validar(string nome, string email)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            nome.Trim().Length < 3 ||
            nome.Trim().Length > 120)
            throw new ArgumentException("Nome do participante inválido.");

        if (string.IsNullOrWhiteSpace(email) ||
            !new EmailAddressAttribute().IsValid(email) ||
            email.Trim().Length > 150)
            throw new ArgumentException("E-mail do participante inválido.");
    }
}