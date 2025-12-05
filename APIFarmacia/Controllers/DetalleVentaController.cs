using APIFarmacia.Data;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleVentaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DetalleVentaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Listar todos los items vendidos (Reporte global)
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var detalles = await _context.DetallesVenta
                .Include(d => d.Venta)
                    .ThenInclude(v => v.Usuario)
                .Include(d => d.Medicamento)
                .AsNoTracking()
                .OrderByDescending(d => d.Venta.Fecha_Venta)
                .ToListAsync();

            return Ok(detalles);
        }

        // GET: Ver items vendidos de un medicamento específico
        [HttpGet("producto/{medicamentoId:int}")]
        public async Task<IActionResult> GetPorProducto(int medicamentoId)
        {
            if (medicamentoId <= 0)
                return BadRequest(new { message = "Id de medicamento inválido." });

            var existeMed = await _context.Medicamentos.AnyAsync(m => m.Id == medicamentoId);
            if (!existeMed)
                return NotFound(new { message = "El medicamento no existe." });

            var detalles = await _context.DetallesVenta
                .Include(d => d.Venta)
                .Where(d => d.Medicamento_Id == medicamentoId)
                .AsNoTracking()
                .ToListAsync();

            return Ok(detalles);
        }
    }
}
