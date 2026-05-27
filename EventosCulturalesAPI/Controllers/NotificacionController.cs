using EventosCulturales.Objetos;
using Microsoft.AspNetCore.Mvc;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificacionController : ControllerBase
    {
        private readonly INotificacion _notificacionServicio;

        public NotificacionController(INotificacion notificacionServicio)
        {
            _notificacionServicio = notificacionServicio;
        }

        [HttpGet]
        public List<Notificacion> GetNotificaciones()
        {
            return _notificacionServicio.GetNotificaciones();
        }

        [HttpPost]
        public string CrearNotificacion(Notificacion notificacion)
        {
            return _notificacionServicio.CrearNotificacion(notificacion);
        }
    }
}