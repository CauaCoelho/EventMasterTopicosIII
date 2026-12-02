using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.Palestrante
{
    public class PalestranteUpdateDTO
    {
        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string Especialidade { get; set; } = string.Empty;
    }
}
