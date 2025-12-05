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
        case "personas":
            loadPersonasUI();
            break;
        default:
            mainContent.innerHTML = `<h2>Sección no encontrada</h2>`;
    }
}

// ==============================================
// 🧪 INTERFAZ DE PERSONAS
// ==============================================
function loadPersonasUI() {
    mainContent.innerHTML = `
        <h2>Personas</h2>
        <button class="btn-primary" id="btnNuevoPer">➕ Nueva Persona</button>

        <table class="tabla">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nombres</th>
                    <th>Apellidos</th>
                    <th>CI</th>
                    <th>Correo</th>
                    <th>Rol</th>
                    <th>Activo</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody id="tablaPersonas"></tbody>
        </table>

        <!-- MODAL -->
        <div id="modalPer" class="modal">
            <div class="modal-content">
                <h3 id="modalTitulo">Nueva Persona</h3>
                <form id="formPer">
                    <input type="hidden" id="perId">
                    <label>Nombres</label>
                    <input type="text" id="perNombres" required>
                    <label>Apellidos</label>
                    <input type="text" id="perApellidos" required>
                    <label>CI</label>
                    <input type="text" id="perCi" required>
                    <label>Correo</label>
                    <input type="email" id="perCorreo" required>
                    <label>Rol ID</label>
                    <input type="number" id="perRol" min="1" required>
                    <label>Activo</label>
                    <input type="checkbox" id="perActivo" checked>
                    <button type="submit" class="btn-primary">Guardar</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModal">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadPersonas();
    document.getElementById("btnNuevoPer").addEventListener("click", abrirModalNuevo);
}

// ==============================================
// 📥 OBTENER PERSONAS
// ==============================================
async function loadPersonas() {
    const token = localStorage.getItem("token");

    try {
        const res = await fetch("https://localhost:7254/api/Persona", {
            headers: { "Authorization": `Bearer ${token}` }
        });
        if (!res.ok) throw new Error("Error al cargar personas");

        const data = await res.json();
        const tbody = document.getElementById("tablaPersonas");
        tbody.innerHTML = "";

        data.forEach(per => {
            tbody.innerHTML += `
                <tr>
                    <td>${per.id}</td>
                    <td>${per.nombres}</td>
                    <td>${per.apellidos}</td>
                    <td>${per.ci}</td>
                    <td>${per.correo}</td>
                    <td>${per.rol.nombre}</td>
                    <td>${per.activo ? "Sí" : "No"}</td>
                    <td>
                        <button class="btn-edit" 
                            onclick="editarPer(${per.id}, '${per.nombres}', '${per.apellidos}', '${per.ci}', '${per.correo}', ${per.rol.id}, ${per.activo})">
                            ✏ Editar
                        </button>
                        <button class="btn-delete" onclick="eliminarPer(${per.id})">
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
    document.getElementById("modalTitulo").textContent = "Nueva Persona";
    document.getElementById("formPer").reset();
    document.getElementById("perId").value = "";
    document.getElementById("modalPer").style.display = "flex";
}

function editarPer(id, nombres, apellidos, ci, correo, rolId, activo) {
    document.getElementById("modalTitulo").textContent = "Editar Persona";
    document.getElementById("perId").value = id;
    document.getElementById("perNombres").value = nombres;
    document.getElementById("perApellidos").value = apellidos;
    document.getElementById("perCi").value = ci;
    document.getElementById("perCorreo").value = correo;
    document.getElementById("perRol").value = rolId;
    document.getElementById("perActivo").checked = activo;
    document.getElementById("modalPer").style.display = "flex";
}

// Cerrar modal
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModal" || e.target.classList.contains("modal")) {
        document.getElementById("modalPer").style.display = "none";
    }
});

// ==============================================
// 💾 GUARDAR / ACTUALIZAR
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id !== "formPer") return;
    e.preventDefault();

    const token = localStorage.getItem("token");
    const persona = {
        nombres: perNombres.value,
        apellidos: perApellidos.value,
        ci: perCi.value,
        correo: perCorreo.value,
        rol_Id: Number(perRol.value),
        activo: perActivo.checked,
        password: "" // se gestiona en AuthController
    };

    const id = perId.value;
    const url = id
        ? `https://localhost:7254/api/Persona/${id}`
        : "https://localhost:7254/api/Persona";

    const method = id ? "PUT" : "POST";

    const res = await fetch(url, {
        method,
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify(persona)
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("❌ " + (msg.message || msg.error));
        return;
    }

    alert(id ? "Persona actualizada" : "Persona creada");
    modalPer.style.display = "none";
    loadPersonas();
});

// ==============================================
// 🗑 ELIMINAR PERSONA
// ==============================================
async function eliminarPer(id) {
    if (!confirm("¿Seguro que deseas eliminar esta persona?")) return;

    const token = localStorage.getItem("token");
    const res = await fetch(`https://localhost:7254/api/Persona/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("Error: " + (msg.message || msg.error));
        return;
    }

    alert("Persona eliminada");
    loadPersonas();
}
