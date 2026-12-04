using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.Organizador
{
    public class OrganizadorCreateDTO
    {
        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Telefone { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 8)]
        public string? Senha { get; set; }
    }
}
