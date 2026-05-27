const API = "https://localhost:7056/index.html";

function login() {
    const email = email.value;
    const password = password.value;

    fetch(`${API}/usuario/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password })
    })
        .then(r => r.json())
        .then(data => {
            localStorage.setItem("usuario", JSON.stringify(data));
            if (data.rol === "Organizador") location.href = "organizador.html";
            else if (data.rol === "Admin") location.href = "admin.html";
            else location.href = "index.html";
        });
}

function registrar() {
    fetch(`${API}/usuario`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            nombre: nombre.value,
            email: email.value,
            password: password.value,
            rol: rol.value
        })
    }).then(() => location.href = "login.html");
}

function logout() {
    localStorage.clear();
    location.href = "login.html";
}