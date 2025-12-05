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
        case "home":
            mainContent.innerHTML = `
                <h2>Bienvenido al Dashboard</h2>
                <p>Seleccione una opción del menú para administrar el inventario.</p>
            `;
            break;

        case "medicamentos":
            loadMedicamentosUI();
            break;

        case "proveedores":
            loadProveedoresUI();
            break;

        case "personas":
            loadPersonasUI();
            break;

        case "ventas":
            loadVentasUI();
            break;

        case "alertas":
            loadAlertasUI();
            break;

        case "compras":
            loadComprasUI();
            break;


        default:
            mainContent.innerHTML = `<h2>Sección no encontrada</h2>`;
    }
}

// ==============================================
// 🧪 INTERFAZ DE MEDICAMENTOS
// ==============================================
function loadMedicamentosUI() {
    mainContent.innerHTML = `
        <h2>Medicamentos</h2>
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

        <!-- MODAL -->
        <div id="modalMed" class="modal">
            <div class="modal-content">
                <h3 id="modalTitulo">Nuevo Medicamento</h3>
                <form id="formMed">
                    <input type="hidden" id="medId">
                    <label>Nombre Comercial</label>
                    <input type="text" id="medNombre" required>
                    <label>Stock</label>
                    <input type="number" id="medStock" min="1" required>
                    <label>Precio</label>
                    <input type="number" id="medPrecio" min="0" step="0.01" required>
                    <label>ID Proveedor</label>
                    <input type="number" id="medProveedor" min="1" required>
                    <button type="submit" class="btn-primary">Guardar</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModal">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadMedicamentos();
    document.getElementById("btnNuevoMed").addEventListener("click", abrirModalNuevo);
}

// ==============================================
// 📥 OBTENER MEDICAMENTOS (GET)
// ==============================================
async function loadMedicamentos() {
    const token = localStorage.getItem("token");

    try {
        const res = await fetch("https://localhost:7254/api/Medicamento", {
            headers: { "Authorization": `Bearer ${token}` }
        });

        if (!res.ok) throw new Error("Error al cargar medicamentos");

        const data = await res.json();
        const tbody = document.getElementById("tablaMedicamentos");
        tbody.innerHTML = "";

        data.forEach(med => {
            tbody.innerHTML += `
                <tr>
                    <td>${med.id}</td>
                    <td>${med.nombre_Comercial}</td>
                    <td>${med.stock_Actual}</td>
                    <td>${med.precio_Lista}</td>
                    <td>${med.laboratorio_Id}</td>
                    <td>
                        <button class="btn-edit" 
                            onclick="editarMed(${med.id}, '${med.nombre_Comercial}', ${med.stock_Actual}, ${med.precio_Lista}, ${med.laboratorio_Id})">
                            ✏ Editar
                        </button>
                        <button class="btn-delete" onclick="eliminarMed(${med.id})">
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
    document.getElementById("modalTitulo").textContent = "Nuevo Medicamento";
    document.getElementById("formMed").reset();
    document.getElementById("medId").value = "";
    document.getElementById("modalMed").style.display = "flex";
}

function editarMed(id, nombre, stock, precio, proveedorId) {
    document.getElementById("modalTitulo").textContent = "Editar Medicamento";
    document.getElementById("medId").value = id;
    document.getElementById("medNombre").value = nombre;
    document.getElementById("medStock").value = stock;
    document.getElementById("medPrecio").value = precio;
    document.getElementById("medProveedor").value = proveedorId;
    document.getElementById("modalMed").style.display = "flex";
}

// Cerrar modal
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModal" || e.target.classList.contains("modal")) {
        document.getElementById("modalMed").style.display = "none";
    }
});

// ==============================================
// 💾 GUARDAR / ACTUALIZAR MEDICAMENTO (POST / PUT)
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id === "formMed") {
        e.preventDefault();

        const token = localStorage.getItem("token");
        const medicamento = {
            nombre_Comercial: medNombre.value,
            Stock_Actual: Number(medStock.value),
            Precio_Lista: Number(medPrecio.value),
            Laboratorio_Id: Number(medProveedor.value),
            Nombre_Generico: "",
            Codigo_Barras: "00000000", // placeholder obligatorio
            Descripcion: "",
            Stock_Minimo: 0,
            Fecha_Vencimiento: new Date(Date.now() + 365 * 24 * 60 * 60 * 1000),
            Requiere_Receta: false,
            Categoria_Id: 1,
            Presentacion_Id: 1
        };

        const id = medId.value;
        const url = id
            ? `https://localhost:7254/api/Medicamento/${id}`
            : "https://localhost:7254/api/Medicamento";
        const method = id ? "PUT" : "POST";

        const res = await fetch(url, {
            method,
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(medicamento)
        });

        if (!res.ok) {
            const msg = await res.json();
            alert("❌ " + (msg.message || msg.error || "Error al guardar el medicamento"));
            return;
        }

        alert(id ? "Medicamento actualizado" : "Medicamento creado");
        modalMed.style.display = "none";
        loadMedicamentos();
    }
});

// ==============================================
// 🗑 ELIMINAR MEDICAMENTO (DELETE)
// ==============================================
async function eliminarMed(id) {
    if (!confirm("¿Seguro que deseas eliminar este medicamento?")) return;

    const token = localStorage.getItem("token");

    const res = await fetch(`https://localhost:7254/api/Medicamento/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (!res.ok) {
        const msg = await res.json();
        alert("Error: " + (msg.message || msg.error));
        return;
    }

    alert("Medicamento eliminado");
    loadMedicamentos();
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
                    <th>Razón Social</th>
                    <th>NIT</th>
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
                <h3 id="modalProvTitulo">Nuevo Proveedor</h3>

                <form id="formProv">
                    <input type="hidden" id="provId">
                    <label>Razón Social</label>
                    <input type="text" id="provRazon" required>
                    <label>NIT</label>
                    <input type="text" id="provNit" required>
                    <label>Teléfono</label>
                    <input type="text" id="provTelefono">
                    <label>Correo</label>
                    <input type="email" id="provCorreo">
                    <button type="submit" class="btn-primary">Guardar</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModalProv">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadProveedores();
    document.getElementById("btnNuevoProv").addEventListener("click", abrirModalNuevoProv);
}

// ==============================================
// 📥 OBTENER PROVEEDORES (GET)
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
                    <td>${p.razon_Social}</td>
                    <td>${p.nit}</td>
                    <td>${p.telefono ?? ""}</td>
                    <td>${p.correo ?? ""}</td>
                    <td>
                        <button class="btn-edit"
                            onclick="editarProv(${p.id}, '${p.razon_Social}', '${p.nit}', '${p.telefono ?? ""}', '${p.correo ?? ""}')">
                            ✏ Editar
                        </button>
                        <button class="btn-delete" onclick="eliminarProv(${p.id})">
                            🗑 Eliminar
                        </button>
                    </td>
                </tr>
            `;
        });
    } catch (err) {
        alert(err.message);
    }
}

// ==============================================
// 📝 MODAL CREAR / EDITAR PROVEEDOR
// ==============================================
function abrirModalNuevoProv() {
    document.getElementById("modalProvTitulo").textContent = "Nuevo Proveedor";
    document.getElementById("formProv").reset();
    document.getElementById("provId").value = "";
    document.getElementById("modalProv").style.display = "flex";
}

function editarProv(id, razon, nit, telefono, correo) {
    document.getElementById("modalProvTitulo").textContent = "Editar Proveedor";
    document.getElementById("provId").value = id;
    document.getElementById("provRazon").value = razon;
    document.getElementById("provNit").value = nit;
    document.getElementById("provTelefono").value = telefono;
    document.getElementById("provCorreo").value = correo;
    document.getElementById("modalProv").style.display = "flex";
}

// Cerrar modal proveedor
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModalProv" || e.target.classList.contains("modal")) {
        document.getElementById("modalProv").style.display = "none";
    }
});

// ==============================================
// 💾 GUARDAR / ACTUALIZAR PROVEEDOR (POST / PUT)
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id === "formProv") {
        e.preventDefault();

        const token = localStorage.getItem("token");
        const proveedor = {
            razonSocial: provRazon.value,
            nit: provNit.value,
            telefono: provTelefono.value,
            correo: provCorreo.value
        };

        const id = provId.value;
        const url = id
            ? `https://localhost:7254/api/Proveedor/${id}`
            : `https://localhost:7254/api/Proveedor`;
        const method = id ? "PUT" : "POST";

        const res = await fetch(url, {
            method,
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(proveedor)
        });

        const data = await res.json();

        if (!res.ok) {
            alert("❌ " + (data.message || "Error al guardar proveedor"));
            return;
        }

        alert(data.message);
        document.getElementById("modalProv").style.display = "none";
        loadProveedores();
    }
});

// ==============================================
// 🗑 ELIMINAR PROVEEDOR (DELETE)
// ==============================================
async function eliminarProv(id) {
    if (!confirm("¿Seguro que deseas eliminar este proveedor?")) return;

    const token = localStorage.getItem("token");

    const res = await fetch(`https://localhost:7254/api/Proveedor/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    const data = await res.json();

    if (!res.ok) {
        alert("❌ " + (data.message || "Error al eliminar proveedor"));
        return;
    }

    alert(data.message);
    loadProveedores();
}
// ==============================================
// 🧑 INTERFAZ DE PERSONAS
// ==============================================
function loadPersonasUI() {
    mainContent.innerHTML = `
        <h2>Personas</h2>
        <button class="btn-primary" id="btnNuevoPersona">➕ Nueva Persona</button>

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
        <div id="modalPersona" class="modal">
            <div class="modal-content">
                <h3 id="modalPersonaTitulo">Nueva Persona</h3>
                <form id="formPersona">
                    <input type="hidden" id="personaId">

                    <label>Nombres</label>
                    <input type="text" id="personaNombres" required>

                    <label>Apellidos</label>
                    <input type="text" id="personaApellidos" required>

                    <label>CI</label>
                    <input type="text" id="personaCi" required>

                    <label>Correo</label>
                    <input type="email" id="personaCorreo" required>

                    <label>Rol</label>
                    <select id="personaRol" required></select>

                    <label>Activo</label>
                    <input type="checkbox" id="personaActivo" checked>

                    <button type="submit" class="btn-primary">Guardar</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModalPersona">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadRolesDropdown();
    loadPersonas();
    document.getElementById("btnNuevoPersona").addEventListener("click", abrirModalNuevoPersona);
}

// ==============================================
// 📥 CARGAR PERSONAS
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

        data.forEach(p => {
            tbody.innerHTML += `
                <tr>
                    <td>${p.id}</td>
                    <td>${p.nombres}</td>
                    <td>${p.apellidos}</td>
                    <td>${p.ci}</td>
                    <td>${p.correo}</td>
                    <td>${p.rol.nombre}</td>
                    <td>${p.activo ? "Sí" : "No"}</td>
                    <td>
                        <button class="btn-edit" onclick="editarPersona(${p.id}, '${p.nombres}', '${p.apellidos}', '${p.ci}', '${p.correo}', ${p.rol.id}, ${p.activo})">✏ Editar</button>
                        <button class="btn-delete" onclick="eliminarPersona(${p.id})">🗑 Eliminar</button>
                    </td>
                </tr>
            `;
        });
    } catch (err) {
        alert(err.message);
    }
}

// ==============================================
// 📌 MODAL NUEVO / EDITAR
// ==============================================
function abrirModalNuevoPersona() {
    document.getElementById("modalPersonaTitulo").textContent = "Nueva Persona";
    document.getElementById("formPersona").reset();
    document.getElementById("personaId").value = "";
    document.getElementById("modalPersona").style.display = "flex";
}

function editarPersona(id, nombres, apellidos, ci, correo, rolId, activo) {
    document.getElementById("modalPersonaTitulo").textContent = "Editar Persona";
    document.getElementById("personaId").value = id;
    document.getElementById("personaNombres").value = nombres;
    document.getElementById("personaApellidos").value = apellidos;
    document.getElementById("personaCi").value = ci;
    document.getElementById("personaCorreo").value = correo;
    document.getElementById("personaRol").value = rolId;
    document.getElementById("personaActivo").checked = activo;
    document.getElementById("modalPersona").style.display = "flex";
}

// ==============================================
// 🔒 CERRAR MODAL
// ==============================================
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModalPersona" || e.target.classList.contains("modal")) {
        document.getElementById("modalPersona").style.display = "none";
    }
});

// ==============================================
// 💾 GUARDAR / ACTUALIZAR PERSONA
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id !== "formPersona") return;
    e.preventDefault();

    const token = localStorage.getItem("token");
    const persona = {
        nombres: personaNombres.value,
        apellidos: personaApellidos.value,
        ci: personaCi.value,
        correo: personaCorreo.value,
        rol_Id: Number(personaRol.value),
        activo: personaActivo.checked
    };

    const id = personaId.value;
    const url = id
        ? `https://localhost:7254/api/Persona/${id}`
        : `https://localhost:7254/api/Persona`;

    const method = id ? "PUT" : "POST";

    const res = await fetch(url, {
        method,
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify(persona)
    });

    const data = await res.json();
    if (!res.ok) {
        alert("❌ " + (data.message || "Error al guardar persona"));
        return;
    }

    alert(data.message);
    document.getElementById("modalPersona").style.display = "none";
    loadPersonas();
});

// ==============================================
// 🗑 ELIMINAR PERSONA
// ==============================================
async function eliminarPersona(id) {
    if (!confirm("¿Seguro que deseas eliminar esta persona?")) return;

    const token = localStorage.getItem("token");
    const res = await fetch(`https://localhost:7254/api/Persona/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    const data = await res.json();
    if (!res.ok) {
        alert("❌ " + (data.message || "Error al eliminar persona"));
        return;
    }

    alert(data.message);
    loadPersonas();
}

// ==============================================
// 📥 CARGAR ROLES EN SELECT
// ==============================================
async function loadRolesDropdown() {
    const token = localStorage.getItem("token");
    const select = document.getElementById("personaRol");
    select.innerHTML = "";

    try {
        const res = await fetch("https://localhost:7254/api/Rol", {
            headers: { "Authorization": `Bearer ${token}` }
        });
        if (!res.ok) throw new Error("Error al cargar roles");

        const roles = await res.json();
        roles.forEach(r => {
            select.innerHTML += `<option value="${r.id}">${r.nombre}</option>`;
        });
    } catch (err) {
        alert(err.message);
    }
}
// ==============================================
// 💰 INTERFAZ DE VENTAS
// ==============================================
function loadVentasUI() {
    mainContent.innerHTML = `
        <h2>Ventas</h2>
        <button class="btn-primary" id="btnNuevaVenta">➕ Registrar Venta</button>

        <table class="tabla">
            <thead>
                <tr>
                    <th>ID Venta</th>
                    <th>Usuario</th>
                    <th>Cliente</th>
                    <th>Método de Pago</th>
                    <th>Fecha</th>
                    <th>Total</th>
                </tr>
            </thead>
            <tbody id="tablaVentas"></tbody>
        </table>

        <!-- MODAL NUEVA VENTA -->
        <div id="modalVenta" class="modal">
            <div class="modal-content">
                <h3 id="modalVentaTitulo">Registrar Nueva Venta</h3>
                <form id="formVenta">
                    <label>Vendedor</label>
                    <select id="ventaUsuario" required></select>

                    <label>Cliente (opcional)</label>
                    <select id="ventaCliente"><option value="">-- Ninguno --</option></select>

                    <label>Método de Pago</label>
                    <select id="ventaMetodoPago" required></select>

                    <h4>Detalles de la venta</h4>
                    <div id="detalleVentaContainer"></div>
                    <button type="button" class="btn-secondary" id="btnAgregarDetalle">➕ Agregar Medicamento</button>

                    <br><br>
                    <button type="submit" class="btn-primary">Registrar Venta</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModalVenta">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadVentas();
    document.getElementById("btnNuevaVenta").addEventListener("click", abrirModalNuevaVenta);
    document.getElementById("btnAgregarDetalle").addEventListener("click", agregarDetalleVenta);
}

// ==============================================
// 📥 CARGAR HISTORIAL DE VENTAS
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
                    <td>${v.usuario.nombres} ${v.usuario.apellidos}</td>
                    <td>${v.cliente ? v.cliente.nombres + ' ' + v.cliente.apellidos : '—'}</td>
                    <td>${v.metodo_Pago.nombre}</td>
                    <td>${new Date(v.fecha_Venta).toLocaleString()}</td>
                    <td>${v.total_Venta.toFixed(2)}</td>
                </tr>
            `;
        });
    } catch (err) {
        alert(err.message);
    }
}

// ==============================================
// 📌 MODAL NUEVA VENTA
// ==============================================
function abrirModalNuevaVenta() {
    document.getElementById("modalVentaTitulo").textContent = "Registrar Nueva Venta";
    document.getElementById("formVenta").reset();
    document.getElementById("detalleVentaContainer").innerHTML = "";
    cargarDropdownsVenta();
    document.getElementById("modalVenta").style.display = "flex";
}

document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModalVenta" || e.target.classList.contains("modal")) {
        document.getElementById("modalVenta").style.display = "none";
    }
});

// ==============================================
// 📦 DETALLES DE VENTA
// ==============================================
function agregarDetalleVenta() {
    const container = document.getElementById("detalleVentaContainer");

    const index = container.children.length;
    const div = document.createElement("div");
    div.classList.add("detalleVentaItem");
    div.innerHTML = `
        <select class="detalleMed" required></select>
        <input type="number" class="detalleCantidad" min="1" placeholder="Cantidad" required>
        <button type="button" class="btn-delete btnEliminarDetalle">Eliminar</button>
    `;
    container.appendChild(div);

    // Cargar medicamentos
    fetch("https://localhost:7254/api/Medicamento", {
        headers: { "Authorization": `Bearer ${localStorage.getItem("token")}` }
    })
        .then(res => res.json())
        .then(meds => {
            const select = div.querySelector(".detalleMed");
            meds.forEach(m => {
                select.innerHTML += `<option value="${m.id}">${m.nombre_Comercial} (Stock: ${m.stock_Actual})</option>`;
            });
        });

    div.querySelector(".btnEliminarDetalle").addEventListener("click", () => div.remove());
}

// ==============================================
// 📥 CARGAR DROPDOWNS (Usuarios, Clientes, Métodos)
// ==============================================
async function cargarDropdownsVenta() {
    const token = localStorage.getItem("token");

    // Usuarios activos
    const resUsuarios = await fetch("https://localhost:7254/api/Persona", { headers: { Authorization: `Bearer ${token}` } });
    const usuarios = await resUsuarios.json();
    const selectUsuario = document.getElementById("ventaUsuario");
    selectUsuario.innerHTML = "";
    usuarios.forEach(u => {
        if (u.activo) selectUsuario.innerHTML += `<option value="${u.id}">${u.nombres} ${u.apellidos}</option>`;
    });

    // Clientes activos
    const selectCliente = document.getElementById("ventaCliente");
    selectCliente.innerHTML = `<option value="">-- Ninguno --</option>`;
    usuarios.forEach(u => {
        if (u.activo) selectCliente.innerHTML += `<option value="${u.id}">${u.nombres} ${u.apellidos}</option>`;
    });

    // Métodos de pago
    const resMetodos = await fetch("https://localhost:7254/api/MetodoPago", { headers: { Authorization: `Bearer ${token}` } });
    const metodos = await resMetodos.json();
    const selectMetodo = document.getElementById("ventaMetodoPago");
    selectMetodo.innerHTML = "";
    metodos.forEach(m => selectMetodo.innerHTML += `<option value="${m.id}">${m.nombre}</option>`);
}

// ==============================================
// 💾 REGISTRAR NUEVA VENTA
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id !== "formVenta") return;
    e.preventDefault();

    const token = localStorage.getItem("token");

    const detalles = [];
    const container = document.getElementById("detalleVentaContainer");
    container.querySelectorAll(".detalleVentaItem").forEach(div => {
        detalles.push({
            medicamentoId: Number(div.querySelector(".detalleMed").value),
            cantidad: Number(div.querySelector(".detalleCantidad").value)
        });
    });

    const venta = {
        usuarioId: Number(ventaUsuario.value),
        clienteId: ventaCliente.value ? Number(ventaCliente.value) : null,
        metodoPagoId: Number(ventaMetodoPago.value),
        detalles
    };

    try {
        const res = await fetch("https://localhost:7254/api/Venta", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(venta)
        });

        const data = await res.json();

        if (!res.ok) {
            alert("❌ " + (data.message || data.error || "Error al registrar venta"));
            return;
        }

        alert(data.message);
        document.getElementById("modalVenta").style.display = "none";
        loadVentas();
    } catch (err) {
        alert(err.message);
    }
});
// ==============================================
// 💊 INTERFAZ DE COMPRAS
// ==============================================
let compras = []; // variable global para guardar compras

function loadComprasUI() {
    mainContent.innerHTML = `
        <h2>Compras</h2>
        <button class="btn-primary" id="btnNuevaCompra">➕ Nueva Compra</button>

        <table class="tabla">
            <thead>
                <tr>
                    <th>Factura</th>
                    <th>Proveedor</th>
                    <th>Usuario</th>
                    <th>Fecha</th>
                    <th>Total</th>
                </tr>
            </thead>
            <tbody id="tablaCompras"></tbody>
        </table>

        <!-- MODAL NUEVA COMPRA -->
        <div id="modalCompra" class="modal">
            <div class="modal-content">
                <h3 id="modalCompraTitulo">Nueva Compra</h3>
                <form id="formCompra">
                    <input type="hidden" id="compraId">

                    <label>Número de Factura</label>
                    <input type="text" id="compraFactura" readonly required>

                    <label>Proveedor</label>
                    <select id="compraProveedor" required></select>

                    <label>Usuario ID</label>
                    <input type="number" id="compraUsuario" min="1" required>

                    <div id="detallesCompraContainer">
                        <h4>Detalles de la Compra</h4>
                        <div class="detalleCompra">
                            <label>Medicamento</label>
                            <select class="compraMedId" required></select>
                            <span class="medParaQueSirve"></span>

                            <label>Cantidad</label>
                            <input type="number" class="compraCantidad" min="1" required>

                            <label>Costo Unitario</label>
                            <input type="number" class="compraCosto" min="0.01" step="0.01" required>
                        </div>
                    </div>
                    <button type="button" class="btn-secondary" id="btnAgregarDetalle">➕ Agregar otro medicamento</button>
                    <button type="submit" class="btn-primary">Guardar Compra</button>
                    <button type="button" class="btn-secondary" id="btnCerrarModalCompra">Cancelar</button>
                </form>
            </div>
        </div>
    `;

    loadCompras();
    document.getElementById("btnNuevaCompra").addEventListener("click", abrirModalNuevaCompra);
    document.getElementById("btnAgregarDetalle").addEventListener("click", agregarDetalleCompra);
}

// ==============================================
// 📥 CARGAR COMPRAS
// ==============================================
async function loadCompras() {
    const token = localStorage.getItem("token");
    try {
        const res = await fetch("https://localhost:7254/api/Compra", {
            headers: { "Authorization": `Bearer ${token}` }
        });
        if (!res.ok) throw new Error("Error al cargar compras");

        const data = await res.json();
        compras = data; // guardar en variable global
        const tbody = document.getElementById("tablaCompras");
        tbody.innerHTML = "";

        data.forEach(c => {
            tbody.innerHTML += `
                <tr>
                    <td>${c.numero_Factura}</td>
                    <td>${c.proveedor.razon_Social}</td>
                    <td>${c.usuario.nombres} ${c.usuario.apellidos}</td>
                    <td>${new Date(c.fecha_Compra).toLocaleString()}</td>
                    <td>${c.total_Compra.toFixed(2)}</td>
                </tr>
            `;
        });
    } catch (err) {
        alert(err.message);
    }
}

// ==============================================
// 🔢 GENERAR NUEVO NÚMERO DE FACTURA
// ==============================================
function generarNuevaFactura() {
    if (compras.length === 0) return "C-001-0001";

    const numeros = compras.map(c => {
        const parts = c.numero_Factura.split("-");
        return parseInt(parts[2], 10);
    }).filter(n => !isNaN(n));

    const maxNumero = Math.max(...numeros);
    const nuevoNumeroStr = (maxNumero + 1).toString().padStart(4, "0");
    return `C-001-${nuevoNumeroStr}`;
}

// ==============================================
// 📝 MODAL NUEVA COMPRA
// ==============================================
function abrirModalNuevaCompra() {
    document.getElementById("modalCompraTitulo").textContent = "Nueva Compra";
    document.getElementById("formCompra").reset();
    document.getElementById("modalCompra").style.display = "flex";

    // Limpiar detalles existentes
    const container = document.getElementById("detallesCompraContainer");
    container.querySelectorAll(".detalleCompra").forEach((div, i) => { if (i > 0) div.remove(); });

    // Cargar proveedores
    const token = localStorage.getItem("token");
    fetch("https://localhost:7254/api/Proveedor", { headers: { Authorization: `Bearer ${token}` } })
        .then(res => res.json())
        .then(proveedores => {
            const selectProv = document.getElementById("compraProveedor");
            selectProv.innerHTML = "";
            proveedores.forEach(p => selectProv.innerHTML += `<option value="${p.id}">${p.razon_Social}</option>`);
        });

    // Cargar medicamentos para el primer detalle
    cargarMedicamentos();

    // Número de factura automático
    document.getElementById("compraFactura").value = generarNuevaFactura();
}

// ==============================================
// 📦 DETALLES DE COMPRA
// ==============================================
function agregarDetalleCompra() {
    const container = document.getElementById("detallesCompraContainer");
    const div = document.createElement("div");
    div.classList.add("detalleCompra");
    div.innerHTML = `
        <label>Medicamento</label>
        <select class="compraMedId" required></select>
        <span class="medParaQueSirve"></span>

        <label>Cantidad</label>
        <input type="number" class="compraCantidad" min="1" required>

        <label>Costo Unitario</label>
        <input type="number" class="compraCosto" min="0.01" step="0.01" required>
    `;
    container.appendChild(div);
    cargarMedicamentos(div);
}

// ==============================================
// Cargar medicamentos y mostrar “para qué sirve”
// ==============================================
async function cargarMedicamentos(div = document) {
    const token = localStorage.getItem("token");
    const res = await fetch("https://localhost:7254/api/Medicamento", { headers: { Authorization: `Bearer ${token}` } });
    const meds = await res.json();

    const select = div.querySelector(".compraMedId");
    const span = div.querySelector(".medParaQueSirve");
    select.innerHTML = "";
    meds.forEach(m => select.innerHTML += `<option value="${m.id}" data-para="${m.para_Que_Sirve}">${m.nombre_Comercial}</option>`);

    select.addEventListener("change", () => { span.textContent = select.selectedOptions[0].dataset.para; });

    if (select.selectedOptions.length > 0) span.textContent = select.selectedOptions[0].dataset.para;
}

// ==============================================
// Cerrar modal
// ==============================================
document.addEventListener("click", e => {
    if (e.target.id === "btnCerrarModalCompra" || e.target.classList.contains("modal")) {
        document.getElementById("modalCompra").style.display = "none";
    }
});

// ==============================================
// 💾 GUARDAR COMPRA (POST)
// ==============================================
document.addEventListener("submit", async e => {
    if (e.target.id !== "formCompra") return;
    e.preventDefault();

    const token = localStorage.getItem("token");
    const detalles = [];
    const medIds = document.querySelectorAll(".compraMedId");
    const cantidades = document.querySelectorAll(".compraCantidad");
    const costos = document.querySelectorAll(".compraCosto");

    for (let i = 0; i < medIds.length; i++) {
        detalles.push({
            MedicamentoId: Number(medIds[i].value),
            Cantidad: Number(cantidades[i].value),
            CostoUnitario: Number(costos[i].value)
        });
    }

    const compra = {
        NumeroFactura: document.getElementById("compraFactura").value,
        ProveedorId: Number(document.getElementById("compraProveedor").value),
        UsuarioId: Number(document.getElementById("compraUsuario").value),
        Detalles: detalles
    };

    try {
        const res = await fetch("https://localhost:7254/api/Compra", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(compra)
        });

        const data = await res.json();
        if (!res.ok) {
            alert("❌ " + (data.message || data.error || "Error al guardar compra"));
            return;
        }

        alert(data.message);
        document.getElementById("modalCompra").style.display = "none";
        loadCompras();
    } catch (err) {
        alert(err.message);
    }
});


