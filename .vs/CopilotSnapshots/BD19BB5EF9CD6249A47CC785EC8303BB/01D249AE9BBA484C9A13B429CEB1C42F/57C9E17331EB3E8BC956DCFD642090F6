using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs
{
    public class EventoUpdateDTO
    {
        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public DateTime DataInicio { get; set; }

        [Required]
        public DateTime DataFim { get; set; }

        [Range(1, 100000)]
        public int Capacidade { get; set; }
    }
}
