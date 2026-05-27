using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramaURL
{
    public class Matricula
    {
        public int Id { get; set; }
        public Estudiante Estudiante { get; set; }
        public Grupo Grupo { get; set; }
        public AñoEscolar AñoEscolar { get; set; }

        public void RegistrarMatricula(Estudiante estudiante, Grupo grupo, AñoEscolar añoEscolar)
        {
            this.Estudiante = estudiante;
            this.Grupo = grupo;
            this.AñoEscolar = añoEscolar;
        }
    }
}
