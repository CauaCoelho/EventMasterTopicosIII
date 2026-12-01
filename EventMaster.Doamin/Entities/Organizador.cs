
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class Organizador
{
    public int Id { get; private set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; private set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; private set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefone { get; private set; }

    // Relacionamento: um organizador pode ter vários eventos
    public ICollection<Evento> Eventos { get; private set; }
        = new List<Evento>();

    private Organizador() { }

    public static Organizador Criar(
        string nome,
        string email,
        string? telefone)
    {
        Validar(nome, email);

        return new Organizador
        {
            Nome = nome.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Telefone = telefone?.Trim()
        };
    }

    public void Atualizar(
        string nome,
        string email,
        string? telefone)
    {
        Validar(nome, email);

        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        Telefone = telefone?.Trim();
    }

    private static void Validar(string nome, string email)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            nome.Trim().Length < 3)
        {
            throw new ArgumentException(
                "O nome deve possuir pelo menos 3 caracteres.",
                nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(email) ||
            !new EmailAddressAttribute().IsValid(email))
        {
            throw new ArgumentException("E-mail inválido.", nameof(email));
        }
    }
}
