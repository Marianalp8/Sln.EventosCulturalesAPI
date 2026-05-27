using EventosCulturales.Objetos;
using Microsoft.AspNetCore.Mvc;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservaController : ControllerBase
    {
        private readonly IReserva _reservaServicio;

        public ReservaController(IReserva reservaServicio)
        {
            _reservaServicio = reservaServicio;
        }

        [HttpGet]
        public List<Reserva> GetReservas()
        {
            return _reservaServicio.GetReservas();
        }

        [HttpPost]
        public string CrearReserva(Reserva reserva)
        {
            return _reservaServicio.CrearReserva(reserva);
        }
    }
}