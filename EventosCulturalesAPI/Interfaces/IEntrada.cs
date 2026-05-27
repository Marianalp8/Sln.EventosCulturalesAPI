using EventosCulturales.Objetos;

namespace ServiciosEventosCulturalesAPI.Interfaces
{
    public interface IEntrada
    {
        List<Entrada> GetEntradas();

        string CrearEntrada(Entrada entrada);
    }
}
