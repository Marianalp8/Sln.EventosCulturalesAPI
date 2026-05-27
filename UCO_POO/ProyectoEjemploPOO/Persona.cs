using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEjemploPOO
{
    public class Persona 
    {
        private int DocumentoIdentidad;

        private string PrimerNombre;

        private string SegundoNombre;

        private string PrimerApellido;

        private string SegundoApellido;

        private DateOnly FechaNacimiento;

        //Contructor

        public Persona(int documentoIdentidad,
        string primerNombre,
        string segundoNombre,
        string primerApellido,
        string segundoApellido,
        DateOnly fechaNacimiento
        )
        {
            this.DocumentoIdentidad = documentoIdentidad;
            this.PrimerNombre = primerNombre;
            this.SegundoNombre = segundoNombre;
            this.PrimerApellido = primerApellido;
            this.SegundoNombre = segundoApellido;
            this.FechaNacimiento = fechaNacimiento;

        }

        public int ConsultarDocumentoIdentidad(){
            return this.DocumentoIdentidad;
        }

    }
}
