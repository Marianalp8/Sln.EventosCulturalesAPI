using EventosCulturales.Datos;
using EventosCulturales.Objetos;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class NotificacionServicio : INotificacion
    {
        public List<Notificacion> GetNotificaciones()
        {
            return FakeData.Notificaciones;
        }

        public string CrearNotificacion(Notificacion notificacion)
        {
            FakeData.Notificaciones.Add(notificacion);

            return "Notificación enviada correctamente";
        }
    }
}