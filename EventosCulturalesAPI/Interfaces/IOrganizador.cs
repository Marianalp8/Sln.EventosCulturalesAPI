using EventosCulturales.Objetos;

namespace ServiciosEventosCulturalesAPI.Interfaces
{
    public interface IOrganizador
    {
        List<Organizador> GetOrganizadores();

        string CrearOrganizador(Organizador organizador);
    }
}
