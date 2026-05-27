using EventosCulturales.Objetos;

namespace EventosCulturales.Datos
{
    public static class FakeData
    {
        public static List<Usuario> Usuarios = new List<Usuario>()
        {
            new Usuario
            {
                Id = 1,
                Nombre = "Mariana",
                Correo = "mari@gmail.com",
                Password = "123",
                Rol = "Organizador"
            },

            new Usuario
            {
                Id = 2,
                Nombre = "Carlos",
                Correo = "carlos@gmail.com",
                Password = "123",
                Rol = "Usuario"
            }
        };



        public static List<Organizador> Organizadores =
            new List<Organizador>()
        {
            new Organizador
            {
                Id = 1,
                Nombre = "Mariana",
                Correo = "mari@gmail.com"
            }
        };



        public static List<Municipio> Municipios =
            new List<Municipio>()
        {
            new Municipio { Id = 1, Nombre = "Rionegro" },
            new Municipio { Id = 2, Nombre = "Guatapé" },
            new Municipio { Id = 3, Nombre = "Marinilla" },
            new Municipio { Id = 4, Nombre = "La Ceja" },
            new Municipio { Id = 5, Nombre = "El Retiro" },
            new Municipio { Id = 6, Nombre = "Guarne" },
            new Municipio { Id = 7, Nombre = "El Santuario" },
            new Municipio { Id = 8, Nombre = "San Carlos" },
            new Municipio { Id = 9, Nombre = "Cocorná" },
            new Municipio { Id = 10, Nombre = "San Rafael" },
            new Municipio { Id = 11, Nombre = "San Vicente" },
            new Municipio { Id = 12, Nombre = "La Unión" },
            new Municipio { Id = 13, Nombre = "Granada" },
            new Municipio { Id = 14, Nombre = "San Luis" },
            new Municipio { Id = 15, Nombre = "San Francisco" },
            new Municipio { Id = 16, Nombre = "Argelia" },
            new Municipio { Id = 17, Nombre = "Nariño" },
            new Municipio { Id = 18, Nombre = "Concepción" },
            new Municipio { Id = 19, Nombre = "Alejandría" },
            new Municipio { Id = 20, Nombre = "Sonsón" },
            new Municipio { Id = 21, Nombre = "El Carmen de Viboral" },
            new Municipio { Id = 22, Nombre = "El Peñol" },
            new Municipio { Id = 23, Nombre = "Abejorral" }
        };



        public static List<Evento> Eventos =
            new List<Evento>()
        {
            new Evento
            {
                Id = 1,
                Nombre = "Fiesta Nacional de la Empanada",
                Municipio = "Rionegro",
                Categoria = "Gastronómico",
                Fecha = new DateTime(2026, 6, 15),
                Capacidad = 500,
                CapacidadIlimitada = false,
                TieneCosto = true,
                Precio = 25000,
                Organizador = "Mariana",

                InvitadosEspeciales = new List<string>()
                {
                    "Chef Juan Diego",
                    "Grupo Son Habana"
                }
            },

            new Evento
            {
                Id = 2,
                Nombre = "Festival Internacional de Autos Clásicos",
                Municipio = "El Retiro",
                Categoria = "Cultural",
                Fecha = new DateTime(2026, 7, 20),
                Capacidad = 1000,
                CapacidadIlimitada = false,
                TieneCosto = true,
                Precio = 40000,
                Organizador = "Mariana",

                InvitadosEspeciales = new List<string>()
                {
                    "Club Mustang Medellín"
                }
            },

            new Evento
            {
                Id = 3,
                Nombre = "Festival de la Loza",
                Municipio = "El Carmen de Viboral",
                Categoria = "Artesanal",
                Fecha = new DateTime(2026, 8, 10),
                Capacidad = 0,
                CapacidadIlimitada = true,
                TieneCosto = false,
                Precio = 0,
                Organizador = "Mariana",

                InvitadosEspeciales = new List<string>()
            },

            new Evento
            {
                Id = 4,
                Nombre = "Fiestas del Agua y del Retorno",
                Municipio = "San Carlos",
                Categoria = "Cultural",
                Fecha = new DateTime(2026, 12, 5),
                Capacidad = 0,
                CapacidadIlimitada = true,
                TieneCosto = false,
                Precio = 0,
                Organizador = "Mariana",

                InvitadosEspeciales = new List<string>()
                {
                    "Orquesta La 33"
                }
            },

            new Evento
            {
                Id = 5,
                Nombre = "Fiestas de la Paz",
                Municipio = "San Carlos",
                Categoria = "Cultural",
                Fecha = new DateTime(2026, 11, 15),
                Capacidad = 700,
                CapacidadIlimitada = false,
                TieneCosto = false,
                Precio = 0,
                Organizador = "Mariana",

                InvitadosEspeciales = new List<string>()
            },

            new Evento
            {
                Id = 6,
                Nombre = "Fiestas del Maíz",
                Municipio = "Sonsón",
                Categoria = "Gastronómico",
                Fecha = new DateTime(2026, 9, 3),
                Capacidad = 0,
                CapacidadIlimitada = true,
                TieneCosto = false,
                Precio = 0,
                Organizador = "Mariana",

                InvitadosEspeciales = new List<string>()
                {
                    "Grupo Galé"
                }
            },

            new Evento
            {
                Id = 7,
                Nombre = "Festival del Bosque y el Turismo",
                Municipio = "Cocorná",
                Categoria = "Turístico",
                Fecha = new DateTime(2026, 10, 12),
                Capacidad = 300,
                CapacidadIlimitada = false,
                TieneCosto = true,
                Precio = 15000,
                Organizador = "Mariana",

                InvitadosEspeciales = new List<string>()
            }
        };



        public static List<Reserva> Reservas =
            new List<Reserva>()
        {
            new Reserva
            {
                Id = 1,
                Usuario = "Carlos",
                Evento = "Festival de la Loza",
                CantidadEntradas = 2
            },

            new Reserva
            {
                Id = 2,
                Usuario = "Carlos",
                Evento = "Fiestas del Agua y del Retorno",
                CantidadEntradas = 4
            }
        };



        public static List<Entrada> Entradas =
            new List<Entrada>()
        {
            new Entrada
            {
                Id = 1,
                Evento = "Festival de la Loza",
                Precio = 0
            },

            new Entrada
            {
                Id = 2,
                Evento = "Fiestas del Agua y del Retorno",
                Precio = 0
            }
        };



        public static List<Notificacion> Notificaciones =
            new List<Notificacion>()
        {
            new Notificacion
            {
                Id = 1,
                Mensaje = "Nuevo evento disponible: Festival de la Loza",
                UsuarioDestino = "Carlos",
                Fecha = DateTime.Now
            },

            new Notificacion
            {
                Id = 2,
                Mensaje = "Tus entradas para Fiestas del Agua y del Retorno fueron confirmadas",
                UsuarioDestino = "Carlos",
                Fecha = DateTime.Now
            }
        };



        public static List<Reporte> Reportes =
            new List<Reporte>()
        {
            new Reporte
            {
                Evento = "Festival de la Loza",
                TotalReservas = 120,
                CapacidadDisponible = -1,
                Ganancias = 0,
                InvitadosEspeciales = 0
            },

            new Reporte
            {
                Evento = "Festival Internacional de Autos Clásicos",
                TotalReservas = 340,
                CapacidadDisponible = 660,
                Ganancias = 13600000,
                InvitadosEspeciales = 1
            }
        };
    }
}