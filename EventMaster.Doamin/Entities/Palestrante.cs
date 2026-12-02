using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMaster.Domain.Entities
{
    public class Palestrante
    {
        private Palestrante() { }

        public int Id { get; private set; }

        [Required(ErrorMessage = "O nome do palestrante é obrigatório.")]
        [StringLength(120, MinimumLength = 3)]
        public string Nome { get; private set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; private set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string Especialidade { get; private set; } = string.Empty;

        public ICollection<EventoPalestrante> EventoPalestrante
        { get; private set; } = new List<EventoPalestrante>();

        public static Palestrante Criar(
            string nome,
            string email,
            string especialidade)
        {
            Validar(nome, email, especialidade);

            return new Palestrante
            {
                Nome = nome.Trim(),
                Email = email.Trim().ToLowerInvariant(),
                Especialidade = especialidade.Trim()
            };
        }

        public void Atualizar(
            string nome,
            string email,
            string especialidade)
        {
            Validar(nome, email, especialidade);

            Nome = nome.Trim();
            Email = email.Trim().ToLowerInvariant();
            Especialidade = especialidade.Trim();
        }

        private static void Validar(
            string nome,
            string email,
            string especialidade)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException(
                    "O nome do palestrante é obrigatório.", nameof(nome));

            if (nome.Trim().Length < 3 || nome.Trim().Length > 120)
                throw new ArgumentException(
                    "O nome deve ter entre 3 e 120 caracteres.", nameof(nome));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "O e-mail é obrigatório.", nameof(email));

            if (!new EmailAddressAttribute().IsValid(email))
                throw new ArgumentException(
                    "Informe um e-mail válido.", nameof(email));

            if (email.Trim().Length > 150)
                throw new ArgumentException(
                    "O e-mail deve ter no máximo 150 caracteres.", nameof(email));

            if (string.IsNullOrWhiteSpace(especialidade))
                throw new ArgumentException(
                    "A especialidade é obrigatória.", nameof(especialidade));

            if (especialidade.Trim().Length > 120)
                throw new ArgumentException(
                    "A especialidade deve ter no máximo 120 caracteres.",
                    nameof(especialidade));
        }
    }
}
