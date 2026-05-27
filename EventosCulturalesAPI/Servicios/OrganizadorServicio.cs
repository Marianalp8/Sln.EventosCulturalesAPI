using EventosCulturales.Datos;
using EventosCulturales.Objetos;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class OrganizadorServicio : IOrganizador
    {
        public List<Organizador> GetOrganizadores()
        {
            return FakeData.Organizadores;
        }

        public string CrearOrganizador(Organizador organizador)
        {
            FakeData.Organizadores.Add(organizador);

            return "Organizador creado correctamente";
        }
    }
}