const API_URL = "https://localhost:7056/api";

function login() {
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    fetch(`${API_URL}/usuario/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password })
    })
        .then(r => r.json())
        .then(user => {
            sessionStorage.setItem("usuario", JSON.stringify(user));
            window.location.href = "dashboard.html";
        });
}

function registrar() {
    const usuario = {
        nombre: nombre.value,
        email: email.value,
        password: password.value,
        rol: rol.value
    };

    fetch(`${API_URL}/usuario`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(usuario)
    })
        .then(() => location.href = "login.html");
}

function logout() {
    sessionStorage.clear();
    location.href = "../index.html";
}