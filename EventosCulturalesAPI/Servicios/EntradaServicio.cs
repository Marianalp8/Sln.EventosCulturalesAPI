using EventosCulturales.Datos;
using EventosCulturales.Objetos;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class EntradaServicio : IEntrada
    {
        public List<Entrada> GetEntradas()
        {
            return FakeData.Entradas;
        }

        public string CrearEntrada(Entrada entrada)
        {
            FakeData.Entradas.Add(entrada);

            return "Entrada creada correctamente";
        }
    }
}
