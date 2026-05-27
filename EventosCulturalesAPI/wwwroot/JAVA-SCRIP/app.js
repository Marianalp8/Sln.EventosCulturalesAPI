const API = "https://localhost:7056/api";

// ===== USUARIO =====
async function apiLogin(correo, clave) {
    const res = await fetch(`${API}/Usuario/login?correo=${correo}&clave=${clave}`);
    if (!res.ok) throw new Error("Credenciales inválidas");
    return await res.json();
}

async function apiRegistrar(usuario) {
    await fetch(`${API}/Usuario`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(usuario)
    });
}

// ===== EVENTOS =====
async function apiEventos() {
    const res = await fetch(`${API}/Evento`);
    return await res.json();
}

async function apiCrearEvento(evento) {
    await fetch(`${API}/Evento`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(evento)
    });
}

// ===== RESERVAS =====
async function apiReservar(eventoId, usuarioId) {
    await fetch(`${API}/Reserva`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ eventoId, usuarioId })
    });
}

async function apiReservasUsuario(id) {
    const res = await fetch(`${API}/Reserva/usuario/${id}`);
    return await res.json();
}

// ===== REPORTES =====
async function apiReporteOrganizador(id) {
    const res = await fetch(`${API}/Reporte/organizador/${id}`);
    return await res.json();
}