// See https://aka.ms/new-console-template for more information
using ProyectoEjemploPOO;

Console.WriteLine("Hello, World!");

Persona objetoPersonaLuara = new Persona(1036448176, "Laura", "María", "Lopera", "Mazo", new DateOnly(2010,10,1));

Persona objetoPersonaNathalia = new Persona(100473455, "Nathalia", "", "Ramirez", "Alzate", new DateOnly(2001, 08, 5));

Console.WriteLine($"El valor enviado fue: {objetoPersonaLuara.ConsultarDocumentoIdentidad()}");

Console.WriteLine($"La edad de {objetoPersonaLuara.ConsultarPrimerNombre} es:{objetoPersonaLuara.CalcularEdad}");
Console.WriteLine($"La edad de {objetoPersonaNathalia.ConsultarPrimerNombre} es:{objetoPersonaNathalia.CalcularEdad}");

Console.ReadLine();
