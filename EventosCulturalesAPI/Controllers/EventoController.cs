using EventosCulturales.Objetos;
using Microsoft.AspNetCore.Mvc;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventoController : ControllerBase
    {
        private readonly IEvento _eventoServicio;

        public EventoController(IEvento eventoServicio)
        {
            _eventoServicio = eventoServicio;
        }

        [HttpGet]
        public List<Evento> GetEventos()
        {
            return _eventoServicio.GetEventos();
        }

        [HttpPost]
        public string CrearEvento(Evento evento)
        {
            return _eventoServicio.CrearEvento(evento);
        }
    }
}