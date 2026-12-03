using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace EventMaster.Domain.Entities;

public class Certificado
{
    private Certificado() { }

    public int Id { get; private set; }

    [Required]
    [StringLength(64)]
    public string CodigoValidacao { get; private set; }
        = string.Empty;

    [Required]
    [StringLength(150)]
    public string Titulo { get; private set; }
        = string.Empty;

    public DateTime DataEmissao { get; private set; }

    public int CheckInId { get; private set; }

    public CheckIn CheckIn { get; private set; } = null!;

    public static Certificado Criar(
        string titulo,
        int checkInId)
    {
        if (string.IsNullOrWhiteSpace(titulo) ||
            titulo.Trim().Length > 150)
            throw new ArgumentException("Título inválido.");

        if (checkInId <= 0)
            throw new ArgumentException("Check-in inválido.");

        return new Certificado
        {
            Titulo = titulo.Trim(),
            CheckInId = checkInId,
            CodigoValidacao = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(24)),
            DataEmissao = DateTime.UtcNow
        };
    }
}
