using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CompraController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Historial de Compras
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Usuario)
                .OrderByDescending(c => c.Fecha_Compra)
                .ToListAsync());
        }

        // POST: Registrar Compra (Aumenta Stock)
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CompraCreaDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Crear Cabecera
                var compra = new Compra
                {
                    // CORREGIDO AQUÍ: Usamos el nombre que acabamos de poner en el Modelo
                    Numero_Factura = dto.NumeroFactura,
                    Proveedor_Id = dto.ProveedorId,
                    Usuario_Id = dto.UsuarioId,
                    Fecha_Compra = DateTime.Now,
                    Total_Compra = 0
                };

                _context.Compras.Add(compra);
                await _context.SaveChangesAsync();

                decimal total = 0;

                // 2. Procesar Detalles
                foreach (var item in dto.Detalles)
                {
                    var med = await _context.Medicamentos.FindAsync(item.MedicamentoId);
                    if (med == null) throw new Exception($"Medicamento ID {item.MedicamentoId} no existe.");

                    // LOGICA DE NEGOCIO: Aumentar Stock
                    med.Stock_Actual += item.Cantidad;

                    decimal costoTotalItem = item.CostoUnitario * item.Cantidad;

                    var detalle = new Detalle_Compra
                    {
                        Compra_Id = compra.Id,
                        Medicamento_Id = item.MedicamentoId,
                        Cantidad = item.Cantidad,
                        Costo_Unitario = item.CostoUnitario
                    };

                    _context.DetallesCompra.Add(detalle);
                    total += costoTotalItem;
                }

                // 3. Cerrar Compra
                compra.Total_Compra = total;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new { message = "Compra registrada y stock actualizado.", idCompra = compra.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}