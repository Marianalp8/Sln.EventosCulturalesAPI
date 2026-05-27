function reservar(idEvento) {
    fetch(`${API}/reserva`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ idEvento })
    }).then(() => alert("Reserva exitosa"));
}