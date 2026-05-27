using EventosCulturales.Objetos;

namespace ServiciosEventosCulturalesAPI.Interfaces
{
    public interface IEvento
    {
        List<Evento> GetEventos();

        string CrearEvento(Evento evento);
    }
}