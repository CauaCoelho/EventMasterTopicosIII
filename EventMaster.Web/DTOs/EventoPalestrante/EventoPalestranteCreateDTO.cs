using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.EventoPalestrante
{
    public class EventoPalestranteCreateDTO
    {
        [Required]
        public int EventoId { get; set; }

        [Required]
        public int PalestranteId { get; set; }

        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string TemaApresentacao { get; set; } = string.Empty;

        [Required]
        public DateTime DataInicio { get; set; }

        [Required]
        public DateTime DataFim { get; set; }
    }
}
