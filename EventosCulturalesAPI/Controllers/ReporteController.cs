using EventosCulturales.Objetos;
using Microsoft.AspNetCore.Mvc;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReporteController : ControllerBase
    {
        private readonly IReporte _reporteServicio;

        public ReporteController(IReporte reporteServicio)
        {
            _reporteServicio = reporteServicio;
        }

        [HttpGet]
        public List<Reporte> GetReportes()
        {
            return _reporteServicio.GetReportes();
        }
    }
}