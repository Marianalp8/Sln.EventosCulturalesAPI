using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramaURL
{
    public class Estudiante : Persona
    {
        public int IdEstudiante { get; set; }

        public Grado Grado { get; set; }
        public Grupo Grupo { get; set; }

        public List<Matricula> Matriculas { get; set; }
    }
}
