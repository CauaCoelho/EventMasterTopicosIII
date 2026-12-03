
using System.ComponentModel.DataAnnotations;
using EventMaster.Domain.Enums;

namespace EventMaster.Domain.Entities;

public class Usuario
{
    private Usuario() { }

    public int Id { get; private set; }

    [Required]
    [StringLength(120)]
    public string Nome { get; private set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; private set; } = string.Empty;

    [Required]
    public string SenhaHash { get; private set; } = string.Empty;

    public PerfilUsuario Perfil { get; private set; }

    public bool Ativo { get; private set; } = true;

    public DateTime DataCriacao { get; private set; }

    // Um usuário participante pode estar vinculado a um cadastro na tabela Participantes.
    public int? ParticipanteId { get; private set; }
    public Participante? Participante { get; private set; }

    // Um usuário organizador pode estar vinculado a um cadastro na tabela Organizadores.
    public int? OrganizadorId { get; private set; }
    public Organizador? Organizador { get; private set; }

    public static Usuario Criar(
        string nome,
        string email,
        string senhaHash,
        PerfilUsuario perfil,
        int? participanteId = null,
        int? organizadorId = null)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            nome.Trim().Length < 3 ||
            nome.Trim().Length > 120)
        {
            throw new ArgumentException("Nome inválido.");
        }

        if (string.IsNullOrWhiteSpace(email) ||
            !new EmailAddressAttribute().IsValid(email))
        {
            throw new ArgumentException("E-mail inválido.");
        }

        if (string.IsNullOrWhiteSpace(senhaHash))
        {
            throw new ArgumentException("Senha inválida.");
        }

        if (!Enum.IsDefined(typeof(PerfilUsuario), perfil))
        {
            throw new ArgumentException("Perfil de usuário inválido.");
        }

        if (perfil == PerfilUsuario.Participante &&
            participanteId == null)
        {
            throw new ArgumentException(
                "O participante precisa estar vinculado a um cadastro de participante.");
        }

        if (perfil == PerfilUsuario.Organizador &&
            organizadorId == null)
        {
            throw new ArgumentException(
                "O organizador precisa estar vinculado a um cadastro de organizador.");
        }

        if (perfil != PerfilUsuario.Participante &&
            participanteId != null)
        {
            throw new ArgumentException(
                "Somente participantes podem possuir vínculo com participante.");
        }

        if (perfil != PerfilUsuario.Organizador &&
            organizadorId != null)
        {
            throw new ArgumentException(
                "Somente organizadores podem possuir vínculo com organizador.");
        }

        return new Usuario
        {
            Nome = nome.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            SenhaHash = senhaHash,
            Perfil = perfil,
            Ativo = true,
            DataCriacao = DateTime.UtcNow,
            ParticipanteId = participanteId,
            OrganizadorId = organizadorId
        };
    }

    public void Desativar()
    {
        Ativo = false;
    }

    public void Ativar()
    {
        Ativo = true;
    }

    public void AtualizarSenha(string novaSenhaHash)
    {
        if (string.IsNullOrWhiteSpace(novaSenhaHash))
            throw new ArgumentException("Hash de senha inválido.");

        SenhaHash = novaSenhaHash;
    }
}