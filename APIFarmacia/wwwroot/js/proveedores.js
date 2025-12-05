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
        case "proveedores":
            loadProveedoresUI();
            break;
        default:
            mainContent.innerHTML = `<h2>Sección no encontrada</h2>`;
    }
}

// ==============================================
// 🧪 INTERFAZ DE PROVEEDORES
// ==============================================
function loadProveedoresUI() {
    mainContent.innerHTML = `
        <h2>Proveedores</h2>
        <button class="btn-primary" id="btnNuevoProv">➕ Nuevo Proveedor</button>

        <table class="tabla">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nombre</th>
                    <th>Teléfono</th>
                    <th>Correo</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody id="tablaProveedores"></tbody>
        </table>

        <!-- MODAL -->
        <div id="modalProv" class="modal">
            <div class="modal-content">
                <h3 id="modalTitulo">Nuevo Proveedor</h3>
                <form id="formProv">
                    <input type="hidden" id="provId">
                    <label>Nombre</label>
                    <input type="text" id="provNombre" required>
                    <label>Teléfono</label>
                    <input type="text" id="provTelefono" required>
                    <label>Correo</label>
                    <input type="email" id="provCorreo" required>
                    <button type="submit" class="btn-primary">Guardar</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModal">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadProveedores();
    document.getElementById("btnNuevoProv").addEventListener("click", abrirModalNuevo);
}

// ==============================================
// 📥 OBTENER PROVEEDORES
// ==============================================
async function loadProveedores() {
    const token = localStorage.getItem("token");

    try {
        const res = await fetch("https://localhost:7254/api/Proveedor", {
            headers: { "Authorization": `Bearer ${token}` }
        });
        if (!res.ok) throw new Error("Error al cargar proveedores");

        const data = await res.json();
        const tbody = document.getElementById("tablaProveedores");
        tbody.innerHTML = "";

        data.forEach(p => {
            tbody.innerHTML += `
                <tr>
                    <td>${p.id}</td>
                    <td>${p.nombre}</td>
                    <td>${p.telefono}</td>
                    <td>${p.correo}</td>
                    <td>
                        <button class="btn-edit" 
                            onclick="editarProv(${p.id}, '${p.nombre}', '${p.telefono}', '${p.correo}')">
                            ✏ Editar
                        </button>
                        <button class="btn-delete" onclick="eliminarProv(${p.id})">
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
// 📝 MODAL CREAR / EDITAR
// ==============================================
function abrirModalNuevo() {
    document.getElementById("modalTitulo").textContent = "Nuevo Proveedor";
    document.getElementById("formProv").reset();
    document.getElementById("provId").value = "";
    document.getElementById("modalProv").style.display = "flex";
}

function editarProv(id, nombre, telefono, correo) {
    document.getElementById("modalTitulo").textContent = "Editar Proveedor";
    document.getElementById("provId").value = id;
    document.getElementById("provNombre").value = nombre;
    document.getElementById("provTelefono").value = telefono;
    document.getElementById("provCorreo").value = correo;
    document.getElementById("modalProv").style.display = "flex";
}

// Cerrar modal
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModal" || e.target.classList.contains("modal")) {
        document.getElementById("modalProv").style.display = "none";
    }
});

// ==============================================
// 💾 GUARDAR / ACTUALIZAR
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id !== "formProv") return;
    e.preventDefault();

    const token = localStorage.getItem("token");
    const proveedor = {
        nombre: provNombre.value,
        telefono: provTelefono.value,
        correo: provCorreo.value
    };

    const id = provId.value;
    const url = id
        ? `https://localhost:7254/api/Proveedor/${id}`
        : "https://localhost:7254/api/Proveedor";

    const method = id ? "PUT" : "POST";

    const res = await fetch(url, {
        method,
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify(proveedor)
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("❌ " + (msg.message || msg.error));
        return;
    }

    alert(id ? "Proveedor actualizado" : "Proveedor creado");
    modalProv.style.display = "none";
    loadProveedores();
});

// ==============================================
// 🗑 ELIMINAR PROVEEDOR
// ==============================================
async function eliminarProv(id) {
    if (!confirm("¿Seguro que deseas eliminar este proveedor?")) return;

    const token = localStorage.getItem("token");
    const res = await fetch(`https://localhost:7254/api/Proveedor/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("Error: " + (msg.message || msg.error));
        return;
    }

    alert("Proveedor eliminado");
    loadProveedores();
}
