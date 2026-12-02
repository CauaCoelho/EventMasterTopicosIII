using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.EventoPalestrante
{
    public class EventoPalestranteUpdateDTO
    {
        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string TemaApresentacao { get; set; } = string.Empty;

        [Required]
        public DateTime DataInicio { get; set; }

        [Required]
        public DateTime DataFim { get; set; }
    }
}
