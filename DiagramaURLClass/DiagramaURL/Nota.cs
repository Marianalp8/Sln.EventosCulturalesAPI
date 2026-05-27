using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramaURL
{
    public class Nota
    {
        public int Id { get; set; }
        public double Valor { get; set; }
        public int Periodo { get; set; }
        public Estudiante Estudiante { get; set; }
        public Materia Materia { get; set; }
        
        public void RegistrarNota (double valor, int periodo, Materia materia, Estudiante estudiante)
        {
            this.Valor = valor;
            this.Periodo = periodo;
            this.Materia = materia;
            this.Estudiante = estudiante;
            
        }
    }
}
