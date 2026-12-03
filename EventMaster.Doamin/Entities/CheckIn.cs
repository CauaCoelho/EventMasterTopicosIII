
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class CheckIn
{
    private CheckIn() { }

    public int Id { get; private set; }

    public DateTime DataHoraEntrada { get; private set; }

    [StringLength(120)]
    public string? Responsavel { get; private set; }

    public int IngressoId { get; private set; }

    public Ingresso Ingresso { get; private set; } = null!;

    public Certificado? Certificado { get; private set; }

    public static CheckIn Criar(
        int ingressoId,
        string? responsavel)
    {
        if (ingressoId <= 0)
            throw new ArgumentException("Ingresso inválido.");

        if (responsavel?.Length > 120)
            throw new ArgumentException(
                "Nome do responsável muito longo.");

        return new CheckIn
        {
            IngressoId = ingressoId,
            Responsavel = responsavel?.Trim(),
            DataHoraEntrada = DateTime.UtcNow
        };
    }
}