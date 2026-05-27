using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventosCulturales.Objetos
{
    public class Evento
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Municipio { get; set; }

        public string Categoria { get; set; }

        public DateTime Fecha { get; set; }

        public int Capacidad { get; set; }

        public bool CapacidadIlimitada { get; set; }

        public bool TieneCosto { get; set; }

        public decimal Precio { get; set; }

        public string Organizador { get; set; }

        public List<string> InvitadosEspeciales { get; set; }
    }
}
    