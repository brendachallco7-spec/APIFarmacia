const loginForm = document.getElementById('loginForm');
const errorMessage = document.getElementById('errorMessage');

loginForm.addEventListener('submit', async (e) => {
    e.preventDefault();

    const correo = document.getElementById('correo').value.trim();
    const password = document.getElementById('password').value;

    try {
        const response = await fetch('/api/auth/login', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ correo, password })
        });

        const data = await response.json();

        if (!response.ok) {
            errorMessage.textContent = data.message || 'Error al iniciar sesión';
            return;
        }

        // Guardar token en localStorage
        localStorage.setItem('token', data.token);
        localStorage.setItem('rol', data.rol);

        // Redirigir según rol
        if (data.rol === 'Administrador') {
            window.location.href = '/html/dashboard.html';
        } else if (data.rol === 'Cliente') {
            window.location.href = '/html/cliente.html';
        } else {
            window.location.href = '/html/dashboard.html';
        }

    } catch (error) {
        errorMessage.textContent = 'Error en la conexión con el servidor.';
        console.error(error);
    }
});
