// ============================================== 
// 🔧 Referencias DOM
// ==============================================
const mainContent = document.getElementById("mainContent");
const links = document.querySelectorAll(".sidebar ul li a");

// ==============================================
// 🔐 Cerrar sesión
// ==============================================
document.getElementById("logoutBtn").addEventListener("click", () => {
    localStorage.removeItem("token");
    localStorage.removeItem("rol");
    window.location.href = "../index.html";
});

// ==============================================
// 🔀 Cambio de sección
// ==============================================
links.forEach(link => {
    link.addEventListener("click", e => {
        e.preventDefault();
        if (link.id === "logoutBtn") return;

        links.forEach(l => l.classList.remove("active"));
        link.classList.add("active");

        const section = link.dataset.section;
        loadSection(section);
    });
});

// ==============================================
// 🔒 Validar token
// ==============================================
window.addEventListener("load", () => {
    const token = localStorage.getItem("token");
    const rol = localStorage.getItem("rol");

    if (!token || rol !== "Administrador") {
        alert("Acceso no autorizado");
        window.location.href = "../index.html";
    }
});

// ==============================================
// 📌 Función principal para cargar secciones
// ==============================================
function loadSection(section) {
    switch (section) {
        case "alertas":
            loadAlertasUI();
            break;
        default:
            mainContent.innerHTML = `<h2>Sección no encontrada</h2>`;
    }
}

// ==============================================
// 🧪 INTERFAZ DE ALERTAS
// ==============================================
function loadAlertasUI() {
    mainContent.innerHTML = `
        <h2>Alertas de Inventario</h2>

        <table class="tabla">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Medicamento</th>
                    <th>Stock Actual</th>
                    <th>Stock Mínimo</th>
                    <th>Fecha Última Venta</th>
                    <th>Acción</th>
                </tr>
            </thead>
            <tbody id="tablaAlertas"></tbody>
        </table>
    `;

    loadAlertas();
}

// ==============================================
// 📥 OBTENER ALERTAS
// ==============================================
async function loadAlertas() {
    const token = localStorage.getItem("token");

    try {
        const res = await fetch("https://localhost:7254/api/Alertas", {
            headers: { "Authorization": `Bearer ${token}` }
        });
        if (!res.ok) throw new Error("Error al cargar alertas");

        const data = await res.json();
        const tbody = document.getElementById("tablaAlertas");
        tbody.innerHTML = "";

        data.forEach(a => {
            tbody.innerHTML += `
                <tr>
                    <td>${a.id}</td>
                    <td>${a.medicamentoNombre}</td>
                    <td>${a.stockActual}</td>
                    <td>${a.stockMinimo}</td>
                    <td>${new Date(a.fechaUltimaVenta).toLocaleDateString()}</td>
                    <td>
                        <button class="btn-alert" onclick="resolverAlerta(${a.id})">
                            ✅ Marcar como atendida
                        </button>
                    </td>
                </tr>
            `;
        });
    } catch (error) {
        alert(error.message);
    }
}

// ==============================================
// 🗑 RESOLVER ALERTA
// ==============================================
async function resolverAlerta(id) {
    if (!confirm("¿Desea marcar esta alerta como atendida?")) return;

    const token = localStorage.getItem("token");
    const res = await fetch(`https://localhost:7254/api/Alertas/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("Error: " + (msg.message || msg.error));
        return;
    }

    alert("Alerta atendida");
    loadAlertas();
}
