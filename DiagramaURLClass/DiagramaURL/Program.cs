using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiagramaURL
{
    public class Program
    {
        static void Main(string[] args)
        {
            Grado grado = new Grado();
            grado.Id = 1;
            grado.Nombre = "10";

            Grupo grupo = new Grupo();
            grupo.Id = 2;
            grupo.Nombre = "A";
            grupo.Grado = grado;

            AñoEscolar año = new AñoEscolar();
            año.Id = 3;
            año.Año = 2026;

            Estudiante estudiante = new Estudiante();
            estudiante.Id = 1021683448;
            estudiante.Nombre = "Juan";
            estudiante.Apellido = "Pérez";
            estudiante.Grupo = grupo;

            Docente docente = new Docente();
            docente.Id = 1015678924;
            docente.Nombre = "Carlos";
            docente.Apellido = "Gómez";

            Horario horario = new Horario();
            horario.Id = 4;
            horario.Dia = "Lunes - Jueves";
            horario.Hora = "8:00 am";

            Materia materia = new Materia();
            materia.Id = 5;
            materia.Nombre = "Matemáticas";
            materia.Docente = docente;
            materia.Horario = horario;

            Matricula matricula = new Matricula();
            matricula.Id = 6;
            matricula.Estudiante = estudiante;
            matricula.Grupo = grupo;
            matricula.AñoEscolar = año;

            Nota nota = new Nota();
            nota.Id = 7;
            nota.Valor = 4.5;
            nota.Periodo = 1;
            nota.Materia = materia;

            Console.WriteLine("----- INFORMACIÓN -----");
            Console.WriteLine("Estudiante: " + estudiante.Nombre + " " + estudiante.Apellido);
            Console.WriteLine("EstudianteID: " + estudiante.Id);
            Console.WriteLine("Grado: " + grado.Nombre);
            Console.WriteLine("Grupo: " + grupo.Nombre);
            Console.WriteLine("Año Escolar: " + año.Año);
            Console.WriteLine("Materia: " + materia.Nombre);
            Console.WriteLine("Docente: " + docente.Nombre + " " + docente.Apellido);
            Console.WriteLine("DocenteID: " + docente.Id);
            Console.WriteLine("Horario: " + horario.Dia);
            Console.WriteLine("Hora: " + horario.Hora);
            Console.WriteLine("Nota: " + nota.Valor);
        }
    }
}