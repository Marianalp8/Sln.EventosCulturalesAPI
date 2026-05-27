using EventosCulturales.Objetos;
using Microsoft.AspNetCore.Mvc;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MunicipioController : ControllerBase
    {
        private readonly IMunicipio _municipioServicio;

        public MunicipioController(IMunicipio municipioServicio)
        {
            _municipioServicio = municipioServicio;
        }

        [HttpGet]
        public List<Municipio> GetMunicipios()
        {
            return _municipioServicio.GetMunicipios();
        }
    }
}