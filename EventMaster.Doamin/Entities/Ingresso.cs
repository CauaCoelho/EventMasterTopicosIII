using EventMaster.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace EventMaster.Domain.Entities;

public class Ingresso
{
    private Ingresso() { }

    public int Id { get; private set; }

    [Required]
    [StringLength(64)]
    public string Codigo { get; private set; } = string.Empty;

    public DateTime DataEmissao { get; private set; }

    public StatusIngresso Status { get; private set; }

    public int InscricaoId { get; private set; }

    public Inscricao Inscricao { get; private set; } = null!;

    public CheckIn? CheckIn { get; private set; }

    public static Ingresso Criar(int inscricaoId)
    {
        if (inscricaoId <= 0)
            throw new ArgumentException("Inscrição inválida.");

        return new Ingresso
        {
            Codigo = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(24)),
            DataEmissao = DateTime.UtcNow,
            Status = StatusIngresso.Valido,
            InscricaoId = inscricaoId
        };
    }

    public void Utilizar()
    {
        if (Status != StatusIngresso.Valido)
            throw new InvalidOperationException(
                "Este ingresso não está disponível para utilização.");

        Status = StatusIngresso.Utilizado;
    }

    public void Cancelar()
    {
        if (Status == StatusIngresso.Utilizado)
            throw new InvalidOperationException(
                "Não é possível cancelar um ingresso já utilizado.");

        Status = StatusIngresso.Cancelado;
    }
}