using EventosCulturales.Objetos;
using Microsoft.AspNetCore.Mvc;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EntradaController : ControllerBase
    {
        private readonly IEntrada _entradaServicio;

        public EntradaController(IEntrada entradaServicio)
        {
            _entradaServicio = entradaServicio;
        }

        [HttpGet]
        public List<Entrada> GetEntradas()
        {
            return _entradaServicio.GetEntradas();
        }

        [HttpPost]
        public string CrearEntrada(Entrada entrada)
        {
            return _entradaServicio.CrearEntrada(entrada);
        }
    }
}
