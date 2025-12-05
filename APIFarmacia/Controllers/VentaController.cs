using ApiFarmacia.Dto;
using APIFarmacia.Data;
using APIFarmacia.Models;
using APIFarmacia.Services;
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
            var ventas = await _context.Ventas
                .Include(v => v.Usuario)
                .Include(v => v.Cliente)
                .Include(v => v.Metodo_Pago)
                .OrderByDescending(v => v.Fecha_Venta)
                .AsNoTracking()
                .ToListAsync();

            return Ok(ventas);
        }

        // GET: Una venta específica con sus detalles
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var venta = await _context.Ventas
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Medicamento)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound(new { message = "Venta no encontrada." });

            return Ok(venta);
        }

        // POST: Registrar Venta (Disminuye Stock y genera alertas automáticas)
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] VentaCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validaciones de IDs
            if (dto.UsuarioId <= 0)
                return BadRequest(new { message = "UsuarioId inválido." });

            if (dto.MetodoPagoId <= 0)
                return BadRequest(new { message = "MetodoPagoId inválido." });

            if (dto.ClienteId.HasValue && dto.ClienteId.Value <= 0)
                return BadRequest(new { message = "ClienteId inválido." });

            if (dto.Detalles == null || !dto.Detalles.Any())
                return BadRequest(new { message = "La venta debe tener al menos un detalle." });

            var usuario = await _context.Personas.FindAsync(dto.UsuarioId);
            if (usuario == null || !usuario.Activo)
                return BadRequest(new { message = "El usuario vendedor no existe o está inactivo." });

            if (dto.ClienteId.HasValue)
            {
                var cliente = await _context.Personas.FindAsync(dto.ClienteId.Value);
                if (cliente == null || !cliente.Activo)
                    return BadRequest(new { message = "El cliente no existe o está inactivo." });
            }

            var metodo = await _context.MetodosPago.FindAsync(dto.MetodoPagoId);
            if (metodo == null)
                return BadRequest(new { message = "El método de pago no existe." });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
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

                foreach (var item in dto.Detalles)
                {
                    if (item.MedicamentoId <= 0 || item.Cantidad <= 0)
                        throw new Exception("Los detalles deben tener un MedicamentoId y Cantidad válidos.");

                    var med = await _context.Medicamentos.FindAsync(item.MedicamentoId);
                    if (med == null)
                        throw new Exception($"Medicamento ID {item.MedicamentoId} no existe.");

                    if (med.Stock_Actual < item.Cantidad)
                        throw new Exception($"Stock insuficiente para {med.Nombre_Comercial}. Disponible: {med.Stock_Actual}");

                    decimal precioSnapshot = med.Precio_Lista;
                    if (precioSnapshot <= 0)
                        throw new Exception($"El medicamento {med.Nombre_Comercial} tiene un precio de lista inválido.");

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

                    // ⚠️ Evaluar alertas automáticamente para este medicamento
                    await AlertasService.EvaluarAlertasDeMedicamentoAsync(_context, med);

                    totalVenta += subtotal;
                }

                venta.Total_Venta = totalVenta;

                // Guardamos todo: venta, detalles, cambios en medicamentos y alertas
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
