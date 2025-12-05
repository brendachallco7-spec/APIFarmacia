// 🔧 Referencias DOM
const mainContent = document.getElementById("mainContent");

let medId, medNombre, medStock, medPrecio, medProveedor, modalMed;

// 🔹 Cargar interfaz de medicamentos
function loadMedicamentosUI() {
    mainContent.innerHTML = `
        <div class="contenido">
            <h2 class="titulo-seccion">Medicamentos</h2>
            <button class="btn-primary" id="btnNuevoMed">➕ Nuevo Medicamento</button>

            <table class="tabla">
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Nombre</th>
                        <th>Stock</th>
                        <th>Precio</th>
                        <th>Proveedor</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody id="tablaMedicamentos"></tbody>
            </table>

            <div id="modalMed" class="modal">
                <div class="modal-content">
                    <h3 id="modalTitulo">Nuevo Medicamento</h3>
                    <form id="formMed">
                        <input type="hidden" id="medId">
                        <label>Nombre</label><input type="text" id="medNombre" required>
                        <label>Stock</label><input type="number" id="medStock" min="1" required>
                        <label>Precio</label><input type="number" id="medPrecio" min="0" step="0.01" required>
                        <label>ID Proveedor</label><input type="number" id="medProveedor" min="1" required>
                        <button type="submit" class="btn-primary">Guardar</button>
                        <button type="button" class="btn-secondary" id="btnCerrarModal">Cancelar</button>
                    </form>
                </div>
            </div>
        </div>
    `;

    // Referencias
    medId = document.getElementById("medId");
    medNombre = document.getElementById("medNombre");
    medStock = document.getElementById("medStock");
    medPrecio = document.getElementById("medPrecio");
    medProveedor = document.getElementById("medProveedor");
    modalMed = document.getElementById("modalMed");

    document.getElementById("btnNuevoMed").addEventListener("click", abrirModalNuevo);

    loadMedicamentos();
}

// 🔹 Cargar medicamentos
async function loadMedicamentos() {
    const token = localStorage.getItem("token");
    const res = await fetch("https://localhost:7254/api/Medicamento", {
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (!res.ok) { alert("Error al cargar medicamentos"); return; }

    const data = await res.json();
    const tbody = document.getElementById("tablaMedicamentos");
    tbody.innerHTML = "";

    data.forEach(m => {
        tbody.innerHTML += `
            <tr>
                <td>${m.id}</td>
                <td>${m.nombre}</td>
                <td>${m.stock}</td>
                <td>${m.precio}</td>
                <td>${m.proveedorId}</td>
                <td>
                    <button class="btn-edit" onclick="editarMed(${m.id}, '${m.nombre}', ${m.stock}, ${m.precio}, ${m.proveedorId})">✏ Editar</button>
                    <button class="btn-delete" onclick="eliminarMed(${m.id})">🗑 Eliminar</button>
                </td>
            </tr>
        `;
    });
}

// 🔹 Modal
function abrirModalNuevo() {
    document.getElementById("modalTitulo").textContent = "Nuevo Medicamento";
    document.getElementById("formMed").reset();
    medId.value = "";
    modalMed.style.display = "flex";
}

function editarMed(id, nombre, stock, precio, proveedorId) {
    document.getElementById("modalTitulo").textContent = "Editar Medicamento";
    medId.value = id;
    medNombre.value = nombre;
    medStock.value = stock;
    medPrecio.value = precio;
    medProveedor.value = proveedorId;
    modalMed.style.display = "flex";
}

// Cerrar modal
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModal" || e.target.classList.contains("modal")) {
        modalMed.style.display = "none";
    }
});

// 🔹 Guardar / Actualizar
document.addEventListener("submit", async e => {
    if (e.target.id !== "formMed") return;
    e.preventDefault();

    const token = localStorage.getItem("token");
    const med = {
        nombre: medNombre.value,
        stock: Number(medStock.value),
        precio: Number(medPrecio.value),
        proveedorId: Number(medProveedor.value)
    };

    const url = medId.value
        ? `https://localhost:7254/api/Medicamento/${medId.value}`
        : "https://localhost:7254/api/Medicamento";

    const method = medId.value ? "PUT" : "POST";

    const res = await fetch(url, {
        method,
        headers: { "Content-Type": "application/json", "Authorization": `Bearer ${token}` },
        body: JSON.stringify(med)
    });

    if (!res.ok) { alert("Error al guardar medicamento"); return; }

    alert(medId.value ? "Medicamento actualizado" : "Medicamento creado");
    modalMed.style.display = "none";
    loadMedicamentos();
});

// 🔹 Eliminar
async function eliminarMed(id) {
    if (!confirm("¿Seguro que deseas eliminar este medicamento?")) return;
    const token = localStorage.getItem("token");

    const res = await fetch(`https://localhost:7254/api/Medicamento/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (!res.ok) { alert("Error al eliminar"); return; }

    alert("Medicamento eliminado");
    loadMedicamentos();
}

// 🔒 Validar token
window.addEventListener("load", () => {
    const token = localStorage.getItem("token");
    const rol = localStorage.getItem("rol");
    if (!token || rol !== "Administrador") {
        alert("Acceso no autorizado");
        window.location.href = "../index.html";
    }
    loadMedicamentosUI();

    // Logout
    document.getElementById("logoutBtn").addEventListener("click", () => {
        localStorage.removeItem("token");
        localStorage.removeItem("rol");
        window.location.href = "../index.html";
    });
});
