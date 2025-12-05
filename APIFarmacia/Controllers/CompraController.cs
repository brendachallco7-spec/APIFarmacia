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
            var compras = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Usuario)
                .OrderByDescending(c => c.Fecha_Compra)
                .AsNoTracking()
                .ToListAsync();

            return Ok(compras);
        }

        // POST: Registrar Compra (Aumenta Stock y genera/cierra alertas automáticamente)
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CompraCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Detalles == null || !dto.Detalles.Any())
                return BadRequest(new { message = "La compra debe tener al menos un detalle." });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var proveedor = await _context.Proveedores.FindAsync(dto.ProveedorId);
                if (proveedor == null)
                    return BadRequest(new { message = "El proveedor no existe." });

                var usuario = await _context.Personas.FindAsync(dto.UsuarioId);
                if (usuario == null || !usuario.Activo)
                    return BadRequest(new { message = "El usuario responsable no existe o está inactivo." });

                var compra = new Compra
                {
                    Numero_Factura = dto.NumeroFactura,
                    Proveedor_Id = dto.ProveedorId,
                    Usuario_Id = dto.UsuarioId,
                    Fecha_Compra = DateTime.Now,
                    Total_Compra = 0
                };

                _context.Compras.Add(compra);
                await _context.SaveChangesAsync();

                decimal total = 0;

                foreach (var item in dto.Detalles)
                {
                    if (item.MedicamentoId <= 0 || item.Cantidad <= 0 || item.CostoUnitario <= 0)
                        throw new Exception("Los detalles de compra deben tener MedicamentoId, Cantidad y CostoUnitario válidos.");

                    var med = await _context.Medicamentos.FindAsync(item.MedicamentoId);
                    if (med == null)
                        throw new Exception($"Medicamento ID {item.MedicamentoId} no existe.");

                    // Aumentar Stock
                    med.Stock_Actual += item.Cantidad;

                    // ⚠️ Evaluar alertas automáticamente para este medicamento
                    await AlertasService.EvaluarAlertasDeMedicamentoAsync(_context, med);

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

                compra.Total_Compra = total;

                // Guardamos todo: compra, detalles, cambios en medicamentos y alertas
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
