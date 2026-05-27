const usuario = JSON.parse(sessionStorage.getItem("usuario"));
const API_EVENTOS = "https://localhost:7056/api/Evento";
const API_RESERVA = "https://localhost:7056/api/Reserva";

document.addEventListener("DOMContentLoaded", () => {
    if (usuario.rol === "Organizador") {
        document.getElementById("crearEvento").classList.remove("hidden");
    }
    cargarEventos();
});

async function cargarEventos() {
    const response = await fetch(API_EVENTOS);
    const eventos = await response.json();

    const contenedor = document.getElementById("listaEventos");
    contenedor.innerHTML = "";

    eventos.forEach(e => {
        const disponible = e.reservas < e.capacidad || e.capacidad === 0;

        const card = document.createElement("div");
        card.className = "card";

        card.innerHTML = `
            <h4>${e.nombre}</h4>
            <p>Fecha: ${e.fecha}</p>
            <p>Capacidad: ${e.capacidad === 0 ? "Ilimitada" : e.capacidad}</p>
            <p>Reservas: ${e.reservas}</p>
            ${usuario.rol === "Usuario"
                ? `<button ${!disponible ? "disabled" : ""} onclick="reservar(${e.id})">
                    ${disponible ? "Reservar" : "Agotado"}
                   </button>`
                : ""
            }
        `;

        contenedor.appendChild(card);
    });
}

async function crearEvento() {
    const evento = {
        nombre: nombreEvento.value,
        fecha: fechaEvento.value,
        capacidad: parseInt(capacidadEvento.value)
    };

    await fetch(API_EVENTOS, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(evento)
    });

    nombreEvento.value = "";
    capacidadEvento.value = "";
    cargarEventos();
}

async function reservar(idEvento) {
    await fetch(`${API_RESERVA}/${idEvento}/${usuario.id}`, {
        method: "POST"
    });

    alert("Reserva realizada");
    cargarEventos();
}