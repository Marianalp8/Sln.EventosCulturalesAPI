using EventosCulturales.Datos;
using EventosCulturales.Objetos;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class ReservaServicio : IReserva
    {
        public List<Reserva> GetReservas()
        {
            return FakeData.Reservas;
        }

        public string CrearReserva(Reserva reserva)
        {
            var evento = FakeData.Eventos
                .FirstOrDefault(e => e.Nombre == reserva.Evento);

            if (evento == null)
            {
                return "Evento no encontrado";
            }

            if (evento.CapacidadIlimitada)
            {
                reserva.Id = FakeData.Reservas.Count + 1;

                FakeData.Reservas.Add(reserva);

                return "Reserva realizada correctamente";
            }

            int reservasActuales = FakeData.Reservas
                .Where(r => r.Evento == reserva.Evento)
                .Sum(r => r.CantidadEntradas);

            int cuposDisponibles =
                evento.Capacidad - reservasActuales;

            if (reserva.CantidadEntradas > cuposDisponibles)
            {
                return "No hay cupos suficientes";
            }

            reserva.Id = FakeData.Reservas.Count + 1;

            FakeData.Reservas.Add(reserva);

            return "Reserva realizada correctamente";
        }
    }
}