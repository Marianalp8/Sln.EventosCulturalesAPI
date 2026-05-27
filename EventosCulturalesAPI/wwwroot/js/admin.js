fetch(`${API}/usuario`)
    .then(r => r.json())
    .then(data => {
        const cont = document.getElementById("usuarios");
        data.forEach(u => {
            cont.innerHTML += `<p>${u.nombre} - ${u.rol}</p>`;
        });
    });