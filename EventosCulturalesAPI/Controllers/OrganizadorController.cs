using EventosCulturales.Objetos;
using Microsoft.AspNetCore.Mvc;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizadorController : ControllerBase
    {
        private readonly IOrganizador _organizadorServicio;

        public OrganizadorController(IOrganizador organizadorServicio)
        {
            _organizadorServicio = organizadorServicio;
        }

        [HttpGet]
        public List<Organizador> GetOrganizadores()
        {
            return _organizadorServicio.GetOrganizadores();
        }

        [HttpPost]
        public string CrearOrganizador(Organizador organizador)
        {
            return _organizadorServicio.CrearOrganizador(organizador);
        }
    }
}
