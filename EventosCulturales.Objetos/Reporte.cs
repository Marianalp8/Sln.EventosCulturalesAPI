using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventosCulturales.Objetos
{
    public class Reporte
    {
        public string Evento { get; set; }

        public int TotalReservas { get; set; }

        public int CapacidadDisponible { get; set; }

        public decimal Ganancias { get; set; }

        public int InvitadosEspeciales { get; set; }
    }
}