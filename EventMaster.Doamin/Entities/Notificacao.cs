using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class Notificacao
{
    private Notificacao() { }

    public int Id { get; private set; }

    public int UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;

    [Required]
    [StringLength(120)]
    public string Titulo { get; private set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Mensagem { get; private set; } = string.Empty;

    public DateTime DataCriacao { get; private set; }

    public bool Lida { get; private set; }

    public static Notificacao Criar(
        int usuarioId,
        string titulo,
        string mensagem)
    {
        if (usuarioId <= 0)
            throw new ArgumentException("Usuário inválido.");

        if (string.IsNullOrWhiteSpace(titulo) ||
            titulo.Trim().Length > 120)
            throw new ArgumentException("Título inválido.");

        if (string.IsNullOrWhiteSpace(mensagem) ||
            mensagem.Trim().Length > 1000)
            throw new ArgumentException("Mensagem inválida.");

        return new Notificacao
        {
            UsuarioId = usuarioId,
            Titulo = titulo.Trim(),
            Mensagem = mensagem.Trim(),
            DataCriacao = DateTime.UtcNow,
            Lida = false
        };
    }

    public void MarcarComoLida()
    {
        Lida = true;
    }
}