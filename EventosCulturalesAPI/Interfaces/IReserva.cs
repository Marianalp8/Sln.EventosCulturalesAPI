using EventosCulturales.Objetos;

namespace ServiciosEventosCulturalesAPI.Interfaces
{
    public interface IReserva
    {
        List<Reserva> GetReservas();

        string CrearReserva(Reserva reserva);
    }
}