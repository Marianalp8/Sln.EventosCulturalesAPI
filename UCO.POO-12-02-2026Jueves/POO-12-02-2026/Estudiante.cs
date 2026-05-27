using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_12_02_2026
{
    public class Estudiante: Persona
    {
        public Estudiante() { }

        public string Carrera { get; set; }

        public int Semestre { get; set; }

        public int IdEstudiante { get; set; }
    }
}
