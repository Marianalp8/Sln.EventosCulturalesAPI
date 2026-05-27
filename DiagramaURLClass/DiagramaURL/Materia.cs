using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramaURL
{
    public class Materia
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public Docente Docente { get; set; }
        public Horario Horario { get; set; }
        public List<Nota> Notas { get; set; }
    }
}
