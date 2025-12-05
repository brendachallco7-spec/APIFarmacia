// ============================================== 
// 🔧 Referencias DOM
// ==============================================
const mainContent = document.getElementById("mainContent");
const links = document.querySelectorAll(".sidebar ul li a");

// ==============================================
// 💊 INTERFAZ DE COMPRAS
// ==============================================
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
// 📝 MODAL NUEVA COMPRA
// ==============================================
async function abrirModalNuevaCompra() {
    document.getElementById("modalCompraTitulo").textContent = "Nueva Compra";
    document.getElementById("formCompra").reset();
    document.getElementById("detalleVentaContainer").innerHTML = "";
    document.getElementById("modalCompra").style.display = "flex";

    const token = localStorage.getItem("token");

    // Cargar proveedores
    const resProvs = await fetch("https://localhost:7254/api/Proveedor", { headers: { Authorization: `Bearer ${token}` } });
    const proveedores = await resProvs.json();
    const selectProv = document.getElementById("compraProveedor");
    selectProv.innerHTML = "";
    proveedores.forEach(p => selectProv.innerHTML += `<option value="${p.id}">${p.razon_Social}</option>`);

    // Cargar medicamentos
    cargarMedicamentos();

    // Número de factura automático
    const resCompras = await fetch("https://localhost:7254/api/Compra", { headers: { Authorization: `Bearer ${token}` } });
    const compras = await resCompras.json();
    const ultimaFactura = Math.max(...compras.map(c => Number(c.numero_Factura)), 0);
    document.getElementById("compraFactura").value = ultimaFactura + 1;

    // Limpiar detalles adicionales
    const container = document.getElementById("detallesCompraContainer");
    container.querySelectorAll(".detalleCompra").forEach((div, i) => {
        if (i > 0) div.remove();
    });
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

// Cargar medicamentos y mostrar “para qué sirve”
async function cargarMedicamentos(div = document) {
    const token = localStorage.getItem("token");
    const res = await fetch("https://localhost:7254/api/Medicamento", { headers: { Authorization: `Bearer ${token}` } });
    const meds = await res.json();

    const select = div.querySelector(".compraMedId");
    const span = div.querySelector(".medParaQueSirve");
    select.innerHTML = "";
    meds.forEach(m => select.innerHTML += `<option value="${m.id}" data-para="${m.para_Que_Sirve}">${m.nombre_Comercial}</option>`);

    select.addEventListener("change", () => {
        span.textContent = select.selectedOptions[0].dataset.para;
    });

    // Inicialmente mostrar para el primer medicamento
    if (select.selectedOptions.length > 0) {
        span.textContent = select.selectedOptions[0].dataset.para;
    }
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
