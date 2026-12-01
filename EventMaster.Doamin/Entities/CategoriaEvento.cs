
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

//A categoria não está em enum para que o usuário possa editar/criar novas categorias, caso necessário.
public class CategoriaEvento
{
    public int Id { get; private set; }

    [Required]
    [MaxLength(80)]
    public string Nome { get; private set; } = string.Empty;

    [MaxLength(250)]
    public string? Descricao { get; private set; }

    public ICollection<Evento> Eventos { get; private set; }
        = new List<Evento>();

    private CategoriaEvento() { }

    public static CategoriaEvento Criar(
        string nome,
        string? descricao)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            nome.Trim().Length < 3)
        {
            throw new ArgumentException(
                "O nome da categoria deve possuir pelo menos 3 caracteres.");
        }

        return new CategoriaEvento
        {
            Nome = nome.Trim(),
            Descricao = descricao?.Trim()
        };
    }

    public void Atualizar(string nome, string? descricao)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            nome.Trim().Length < 3)
        {
            throw new ArgumentException("Nome da categoria inválido.");
        }

        Nome = nome.Trim();
        Descricao = descricao?.Trim();
    }
}
