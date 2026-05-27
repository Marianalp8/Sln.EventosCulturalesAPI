const API = "https://localhost:7056/index.html";
fetch(`${API}/evento`)
    .then(r => r.json())
    .then(data => {
        const cont = document.getElementById("listaEventos");
        if (!cont) return;
        cont.innerHTML = "";
        data.forEach(e => {
            cont.innerHTML += `
                <div class="card">
                    <h3>${e.titulo}</h3>
                    <p>${e.fecha}</p>
                    <button onclick="reservar(${e.id})">Reservar</button>
                </div>`;
        });
    });

function crearEvento() {
    fetch(`${API}/evento`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            titulo: titulo.value,
            fecha: fecha.value,
            capacidad: capacidad.value
        })
    }).then(() => alert("Evento creado"));
}