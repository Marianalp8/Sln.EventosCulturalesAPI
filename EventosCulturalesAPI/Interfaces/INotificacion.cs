using EventosCulturales.Objetos;

namespace ServiciosEventosCulturalesAPI.Interfaces
{
    public interface INotificacion
    {
        List<Notificacion> GetNotificaciones();

        string CrearNotificacion(Notificacion notificacion);
    }
}