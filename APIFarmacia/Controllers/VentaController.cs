using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VentaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Historial de Ventas
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Ventas
                .Include(v => v.Usuario)
                .Include(v => v.Cliente)
                .Include(v => v.Metodo_Pago)
                .OrderByDescending(v => v.Fecha_Venta)
                .ToListAsync());
        }

        // GET: Una venta especifica con sus detalles
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Medicamento)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();
            return Ok(venta);
        }

        // POST: Registrar Venta (Disminuye Stock)
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] VentaCreaDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Crear Cabecera
                var venta = new Venta
                {
                    Usuario_Id = dto.UsuarioId,
                    Cliente_Id = dto.ClienteId,
                    Metodo_Pago_Id = dto.MetodoPagoId,
                    Fecha_Venta = DateTime.Now,
                    Total_Venta = 0
                };

                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();

                decimal totalVenta = 0;

                // 2. Procesar Detalles
                foreach (var item in dto.Detalles)
                {
                    var med = await _context.Medicamentos.FindAsync(item.MedicamentoId);
                    if (med == null) throw new Exception($"Medicamento ID {item.MedicamentoId} no existe.");

                    // VALIDACIÓN STOCK
                    if (med.Stock_Actual < item.Cantidad)
                    {
                        throw new Exception($"Stock insuficiente para {med.Nombre_Comercial}. Disponible: {med.Stock_Actual}");
                    }

                    // Calcular precios
                    decimal precioSnapshot = med.Precio_Lista;
                    decimal subtotal = precioSnapshot * item.Cantidad;

                    var detalle = new Detalle_Venta
                    {
                        Venta_Id = venta.Id,
                        Medicamento_Id = item.MedicamentoId,
                        Cantidad = item.Cantidad,
                        Precio_Unitario = precioSnapshot,
                        Subtotal = subtotal
                    };

                    _context.DetallesVenta.Add(detalle);

                    // Disminuir Stock
                    med.Stock_Actual -= item.Cantidad;

                    totalVenta += subtotal;
                }

                // 3. Cerrar Venta
                venta.Total_Venta = totalVenta;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new { message = "Venta registrada exitosamente.", idVenta = venta.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}