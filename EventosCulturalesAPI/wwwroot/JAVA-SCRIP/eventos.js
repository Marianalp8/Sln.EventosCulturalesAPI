const API_EVENTOS = "https://localhost:7056/api/evento";
const API_MUNICIPIOS = "https://localhost:7056/api/municipio";
const usuario = JSON.parse(sessionStorage.getItem("usuario"));

if (!usuario) {
    location.href = "../index.html";
}

if (location.pathname.includes("crearEvento") && usuario.rol !== "Organizador") {
    alert("Acceso no autorizado");
    location.href = "dashboard.html";
}

document.addEventListener("DOMContentLoaded", () => {
    if (document.getElementById("municipio")) {
        cargarMunicipios();
    }
});

function cargarMunicipios() {
    fetch(API_MUNICIPIOS)
        .then(r => r.json())
        .then(data => {
            const select = document.getElementById("municipio");
            data.forEach(m => {
                select.innerHTML += `<option value="${m.id}">${m.nombre}</option>`;
            });
        });
}

function togglePrecio() {
    const tienePrecio = document.getElementById("tienePrecio").value === "true";
    document.getElementById("precio").disabled = !tienePrecio;
}

function crearEvento() {
    const usuario = JSON.parse(sessionStorage.getItem("usuario"));

    const evento = {
        nombre: nombre.value,
        descripcion: descripcion.value,
        municipioId: municipio.value,
        capacidad: ilimitado.checked ? null : capacidad.value,
        capacidadIlimitada: ilimitado.checked,
        tienePrecio: tienePrecio.value === "true",
        precio: tienePrecio.value === "true" ? precio.value : 0,
        organizadorId: usuario.id
    };

    fetch(API_EVENTOS, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(evento)
    })
        .then(() => {
            alert("Evento creado");
            location.href = "dashboard.html";
        });
}