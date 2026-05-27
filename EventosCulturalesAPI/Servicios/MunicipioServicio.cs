using EventosCulturales.Datos;
using EventosCulturales.Objetos;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class MunicipioServicio : IMunicipio
    {
        public List<Municipio> GetMunicipios()
        {
            return FakeData.Municipios;
        }
    }
}