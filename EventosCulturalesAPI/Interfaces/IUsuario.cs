using EventosCulturales.Objetos;

namespace EventosCulturalesAPI.Interfaces
{
    public interface IUsuario
    {
        List<Usuario> GetUsuarios();

        string CrearUsuario(Usuario usuario);

        string Login(string correo, string password);
    }
}
