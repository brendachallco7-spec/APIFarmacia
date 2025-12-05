using APIFarmacia.Data;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleCompraController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DetalleCompraController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/DetalleCompra
        // Para reportes generales de entrada de stock
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var detalles = await _context.DetallesCompra
                .Include(d => d.Compra)
                    .ThenInclude(c => c.Proveedor) // Ver a qué proveedor le compramos
                .Include(d => d.Medicamento)       // Ver qué producto fue
                .OrderByDescending(d => d.Compra.Fecha_Compra)
                .ToListAsync();

            return Ok(detalles);
        }

        // GET: api/DetalleCompra/historial-costos/{medicamentoId}
        // CRÍTICO: Permite ver cómo ha variado el precio de compra de un producto
        [HttpGet("historial-costos/{medicamentoId}")]
        public async Task<IActionResult> GetHistorialCosto(int medicamentoId)
        {
            var historial = await _context.DetallesCompra
                .Include(d => d.Compra)
                .Where(d => d.Medicamento_Id == medicamentoId)
                .OrderByDescending(d => d.Compra.Fecha_Compra)
                .Select(d => new
                {
                    Fecha = d.Compra.Fecha_Compra,
                    Factura = d.Compra.Numero_Factura,
                    Costo = d.Costo_Unitario,
                    CantidadComprada = d.Cantidad
                })
                .ToListAsync();

            if (historial == null || !historial.Any())
                return NotFound(new { message = "No hay registro de compras para este medicamento." });

            return Ok(historial);
        }

        // GET: api/DetalleCompra/por-factura/{compraId}
        // Ver qué venía dentro de una factura específica
        [HttpGet("por-factura/{compraId}")]
        public async Task<IActionResult> GetPorFactura(int compraId)
        {
            var items = await _context.DetallesCompra
                .Include(d => d.Medicamento)
                .Where(d => d.Compra_Id == compraId)
                .ToListAsync();

            if (items == null || !items.Any()) return NotFound();

            return Ok(items);
        }
    }
}