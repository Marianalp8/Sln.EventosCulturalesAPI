using EventosCulturales.Datos;
using EventosCulturales.Objetos;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class EventoServicio : IEvento
    {
        public List<Evento> GetEventos()
        {
            return FakeData.Eventos;
        }

        public string CrearEvento(Evento evento)
        {
            evento.Id = FakeData.Eventos.Count + 1;

            FakeData.Eventos.Add(evento);

            foreach (var usuario in FakeData.Usuarios)
            {
                FakeData.Notificaciones.Add(new Notificacion
                {
                    Id = FakeData.Notificaciones.Count + 1,

                    Mensaje = "Nuevo evento disponible: " + evento.Nombre,

                    UsuarioDestino = usuario.Nombre,

                    Fecha = DateTime.Now
                });
            }

            return "Evento creado correctamente";
        }
    }
}
