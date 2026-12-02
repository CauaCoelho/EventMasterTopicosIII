using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.CategoriaEvento
{
    public class CategoriaEventoCreateDTO
    {
        [Required]
        [StringLength(80, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descricao { get; set; } = string.Empty;
    }
}
