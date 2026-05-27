using EventosCulturales.Datos;
using EventosCulturales.Objetos;
using ServiciosEventosCulturalesAPI.Interfaces;

namespace ServiciosEventosCulturalesAPI.Servicios
{
    public class ReporteServicio : IReporte
    {
        public List<Reporte> GetReportes()
        {
            List<Reporte> reportes = new List<Reporte>();

            foreach (var evento in FakeData.Eventos)
            {
                int totalReservas = FakeData.Reservas
                    .Where(r => r.Evento == evento.Nombre)
                    .Sum(r => r.CantidadEntradas);

                int capacidadDisponible =
                    evento.CapacidadIlimitada
                    ? -1
                    : evento.Capacidad - totalReservas;

                decimal ganancias =
                    evento.TieneCosto
                    ? totalReservas * evento.Precio
                    : 0;

                reportes.Add(new Reporte
                {
                    Evento = evento.Nombre,

                    TotalReservas = totalReservas,

                    CapacidadDisponible = capacidadDisponible,

                    Ganancias = ganancias,

                    InvitadosEspeciales =
                        evento.InvitadosEspeciales.Count
                });
            }

            return reportes;
        }
    }
}