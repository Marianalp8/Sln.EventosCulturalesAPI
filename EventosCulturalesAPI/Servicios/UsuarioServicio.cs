using EventosCulturalesAPI.Interfaces;
using EventosCulturales.Datos;
using EventosCulturales.Objetos;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class UsuarioServicio : IUsuario
    {
        public List<Usuario> GetUsuarios()
        {
            return FakeData.Usuarios;
        }

        public string CrearUsuario(Usuario usuario)
        {
            FakeData.Usuarios.Add(usuario);

            return "Usuario creado correctamente";
        }

        public string Login(string correo, string password)
        {
            var usuario = FakeData.Usuarios.FirstOrDefault
            (
                u => u.Correo == correo && u.Password == password
            );

            if (usuario == null)
            {
                return "Credenciales incorrectas";
            }

            return "Bienvenido " + usuario.Nombre;
        }
    }
}