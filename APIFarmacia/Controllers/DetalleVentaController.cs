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
            // Usamos AsNoTracking para mejorar rendimiento en reportes
            var detalles = await _context.DetallesVenta
                .Include(d => d.Venta)
                    .ThenInclude(v => v.Usuario) // Ver quién lo vendió
                .Include(d => d.Medicamento) // Ver qué producto es
                .AsNoTracking()
                .OrderByDescending(d => d.Venta.Fecha_Venta)
                .ToListAsync();

            return Ok(detalles);
        }

        // GET: Ver items vendidos de un medicamento específico
        [HttpGet("producto/{medicamentoId}")]
        public async Task<IActionResult> GetPorProducto(int medicamentoId)
        {
            var detalles = await _context.DetallesVenta
                .Include(d => d.Venta)
                .Where(d => d.Medicamento_Id == medicamentoId)
                .ToListAsync();

            return Ok(detalles);
        }
    }
}