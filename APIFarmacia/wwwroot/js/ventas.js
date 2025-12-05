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
        case "ventas":
            loadVentasUI();
            break;
        default:
            mainContent.innerHTML = `<h2>Sección no encontrada</h2>`;
    }
}

// ==============================================
// 🧪 INTERFAZ DE VENTAS
// ==============================================
function loadVentasUI() {
    mainContent.innerHTML = `
        <h2>Ventas</h2>
        <button class="btn-primary" id="btnNuevaVenta">➕ Nueva Venta</button>

        <table class="tabla">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Medicamento</th>
                    <th>Cantidad</th>
                    <th>Precio Total</th>
                    <th>Fecha</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody id="tablaVentas"></tbody>
        </table>

        <!-- MODAL -->
        <div id="modalVenta" class="modal">
            <div class="modal-content">
                <h3 id="modalTitulo">Nueva Venta</h3>
                <form id="formVenta">
                    <input type="hidden" id="ventaId">
                    <label>Medicamento ID</label>
                    <input type="number" id="ventaMedId" required>
                    <label>Cantidad</label>
                    <input type="number" id="ventaCantidad" min="1" required>
                    <button type="submit" class="btn-primary">Guardar</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModal">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadVentas();
    document.getElementById("btnNuevaVenta").addEventListener("click", abrirModalNuevo);
}

// ==============================================
// 📥 OBTENER VENTAS
// ==============================================
async function loadVentas() {
    const token = localStorage.getItem("token");

    try {
        const res = await fetch("https://localhost:7254/api/Venta", {
            headers: { "Authorization": `Bearer ${token}` }
        });
        if (!res.ok) throw new Error("Error al cargar ventas");

        const data = await res.json();
        const tbody = document.getElementById("tablaVentas");
        tbody.innerHTML = "";

        data.forEach(v => {
            tbody.innerHTML += `
                <tr>
                    <td>${v.id}</td>
                    <td>${v.medicamentoId}</td>
                    <td>${v.cantidad}</td>
                    <td>${v.precioTotal}</td>
                    <td>${new Date(v.fecha).toLocaleString()}</td>
                    <td>
                        <button class="btn-delete" onclick="eliminarVenta(${v.id})">
                            🗑 Eliminar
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
// 📝 MODAL CREAR
// ==============================================
function abrirModalNuevo() {
    document.getElementById("modalTitulo").textContent = "Nueva Venta";
    document.getElementById("formVenta").reset();
    document.getElementById("ventaId").value = "";
    document.getElementById("modalVenta").style.display = "flex";
}

// Cerrar modal
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModal" || e.target.classList.contains("modal")) {
        document.getElementById("modalVenta").style.display = "none";
    }
});

// ==============================================
// 💾 GUARDAR VENTA
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id !== "formVenta") return;
    e.preventDefault();

    const token = localStorage.getItem("token");
    const venta = {
        medicamentoId: Number(ventaMedId.value),
        cantidad: Number(ventaCantidad.value)
    };

    const res = await fetch("https://localhost:7254/api/Venta", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify(venta)
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("❌ " + (msg.message || msg.error));
        return;
    }

    alert("Venta registrada");
    modalVenta.style.display = "none";
    loadVentas();
});

// ==============================================
// 🗑 ELIMINAR VENTA
// ==============================================
async function eliminarVenta(id) {
    if (!confirm("¿Seguro que deseas eliminar esta venta?")) return;

    const token = localStorage.getItem("token");
    const res = await fetch(`https://localhost:7254/api/Venta/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("Error: " + (msg.message || msg.error));
        return;
    }

    alert("Venta eliminada");
    loadVentas();
}
