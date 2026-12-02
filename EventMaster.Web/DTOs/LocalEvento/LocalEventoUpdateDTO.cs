using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.LocalEvento
{
    public class LocalEventoUpdateDTO
    {
        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Logradouro { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Numero { get; set; } = string.Empty;

        [StringLength(100)]
        public string Complemento { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Bairro { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Cidade { get; set; } = string.Empty;

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string Estado { get; set; } = string.Empty;

        [Required]
        [StringLength(9)]
        public string CEP { get; set; } = string.Empty;

        [Range(1, 100000)]
        public int Capacidade { get; set; }
    }
}
