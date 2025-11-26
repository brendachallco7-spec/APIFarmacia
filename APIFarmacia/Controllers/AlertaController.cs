using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlertaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AlertaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Todas las alertas (Incluye nombres de medicamento y tipo)
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Alertas
                .Include(a => a.Tipo_Alerta)
                .Include(a => a.Medicamento)
                .OrderByDescending(a => a.Fecha_Generacion)
                .ToListAsync());
        }

        // GET: Solo alertas NO resueltas (Pendientes)
        [HttpGet("pendientes")]
        public async Task<IActionResult> GetPendientes()
        {
            return Ok(await _context.Alertas
                .Include(a => a.Tipo_Alerta)
                .Include(a => a.Medicamento)
                .Where(a => a.Resuelto == false)
                .ToListAsync());
        }

        // POST: Crear Alerta
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AlertaCreaDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validar que existan las foráneas
            var existeMed = await _context.Medicamentos.AnyAsync(m => m.Id == dto.MedicamentoId);
            if (!existeMed) return BadRequest("El medicamento no existe.");

            var existeTipo = await _context.Tipo_Alertas.AnyAsync(t => t.Id == dto.TipoAlertaId);
            if (!existeTipo) return BadRequest("El tipo de alerta no existe.");

            var alerta = new Alerta
            {
                Tipo_Alerta_Id = dto.TipoAlertaId,
                Medicamento_Id = dto.MedicamentoId,
                Fecha_Generacion = DateTime.Now,
                Resuelto = false
            };

            _context.Alertas.Add(alerta);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Alerta generada.", id = alerta.Id });
        }

        // PUT: Resolver Alerta (Marcar como atendida)
        [HttpPut("resolver/{id}")]
        public async Task<IActionResult> Resolver(int id)
        {
            var alerta = await _context.Alertas.FindAsync(id);
            if (alerta == null) return NotFound();

            alerta.Resuelto = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Alerta marcada como resuelta." });
        }
    }
}