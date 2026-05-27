using EventosCulturales.Objetos;
using EventosCulturalesAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace ServiciosEventosCulturalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuario _usuarioServicio;

        public UsuarioController(IUsuario usuarioServicio)
        {
            _usuarioServicio = usuarioServicio;
        }

        [HttpGet]
        public List<Usuario> GetUsuarios()
        {
            return _usuarioServicio.GetUsuarios();
        }

        [HttpPost]
        public string CrearUsuario(Usuario usuario)
        {
            return _usuarioServicio.CrearUsuario(usuario);
        }

        [HttpPost("login")]
        public string Login(string correo, string password)
        {
            return _usuarioServicio.Login(correo, password);
        }
    }
}
