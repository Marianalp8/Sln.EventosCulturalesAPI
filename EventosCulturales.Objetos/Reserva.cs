using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventosCulturales.Objetos
{
    public class Reserva
    {
        public int Id { get; set; }

        public string Usuario { get; set; }

        public string Evento { get; set; }

        public int CantidadEntradas { get; set; }
    }
}
