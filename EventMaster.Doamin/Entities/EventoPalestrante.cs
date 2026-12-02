using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMaster.Domain.Entities
{
    public class EventoPalestrante
    {
        private EventoPalestrante() { }

        public int Id { get; private set; }

        public int EventoId { get; private set; }

        public int PalestranteId { get; private set; }

        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string TemaApresentacao { get; private set; }
            = string.Empty;

        public DateTime DataInicio { get; private set; }

        public DateTime DataFim { get; private set; }

        public Evento Evento { get; private set; } = null!;

        public Palestrante Palestrante { get; private set; }
            = null!;

        public static EventoPalestrante Criar(
            int eventoId,
            int palestranteId,
            string temaApresentacao,
            DateTime dataInicio,
            DateTime dataFim)
        {
            Validar(
                eventoId,
                palestranteId,
                temaApresentacao,
                dataInicio,
                dataFim);

            return new EventoPalestrante
            {
                EventoId = eventoId,
                PalestranteId = palestranteId,
                TemaApresentacao = temaApresentacao.Trim(),
                DataInicio = dataInicio,
                DataFim = dataFim
            };
        }

        public void Atualizar(
            string temaApresentacao,
            DateTime dataInicio,
            DateTime dataFim)
        {
            Validar(
                EventoId,
                PalestranteId,
                temaApresentacao,
                dataInicio,
                dataFim);

            TemaApresentacao = temaApresentacao.Trim();
            DataInicio = dataInicio;
            DataFim = dataFim;
        }

        private static void Validar(
            int eventoId,
            int palestranteId,
            string temaApresentacao,
            DateTime dataInicio,
            DateTime dataFim)
        {
            if (eventoId <= 0)
                throw new ArgumentException(
                    "O evento informado é inválido.");

            if (palestranteId <= 0)
                throw new ArgumentException(
                    "O palestrante informado é inválido.");

            if (string.IsNullOrWhiteSpace(temaApresentacao))
                throw new ArgumentException(
                    "O tema da apresentação é obrigatório.");

            if (temaApresentacao.Trim().Length < 3 ||
                temaApresentacao.Trim().Length > 150)
                throw new ArgumentException(
                    "O tema deve ter entre 3 e 150 caracteres.");

            if (dataInicio >= dataFim)
                throw new ArgumentException(
                    "A data inicial deve ser anterior à data final.");
        }
    }
}
