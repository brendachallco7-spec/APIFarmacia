using ApiFarmacia.Dto;
using APIFarmacia.Data;
using APIFarmacia.Dto;
using APIFarmacia.Models;
using APIFarmacia.Services;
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

        // GET: Todas las alertas
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var alertas = await _context.Alertas
                .Include(a => a.Tipo_Alerta)
                .Include(a => a.Medicamento)
                .OrderByDescending(a => a.Fecha_Generacion)
                .ToListAsync();

            return Ok(alertas);
        }

        // GET: Solo alertas NO resueltas
        [HttpGet("pendientes")]
        public async Task<IActionResult> GetPendientes()
        {
            var alertas = await _context.Alertas
                .Include(a => a.Tipo_Alerta)
                .Include(a => a.Medicamento)
                .Where(a => !a.Resuelto)
                .ToListAsync();

            return Ok(alertas);
        }

        // POST: Crear Alerta
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AlertaCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.TipoAlertaId <= 0 || dto.MedicamentoId <= 0)
                return BadRequest(new { message = "Ids de tipo alerta y medicamento deben ser mayores a cero." });

            var medicamento = await _context.Medicamentos.FindAsync(dto.MedicamentoId);
            if (medicamento == null)
                return BadRequest(new { message = "El medicamento no existe." });

            var tipo = await _context.Tipo_Alertas.FindAsync(dto.TipoAlertaId);
            if (tipo == null)
                return BadRequest(new { message = "El tipo de alerta no existe." });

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

        // PUT: Resolver Alerta
        [HttpPut("resolver/{id:int}")]
        public async Task<IActionResult> Resolver(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var alerta = await _context.Alertas.FindAsync(id);
            if (alerta == null)
                return NotFound(new { message = "Alerta no encontrada." });

            if (alerta.Resuelto)
                return BadRequest(new { message = "La alerta ya está resuelta." });

            alerta.Resuelto = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Alerta marcada como resuelta." });
        }
        [HttpPost("recalcular-todas")]
        public async Task<IActionResult> RecalcularTodas()
        {
            var meds = await _context.Medicamentos.ToListAsync();

            foreach (var med in meds)
            {
                await AlertasService.EvaluarAlertasDeMedicamentoAsync(_context, med);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Alertas recalculadas para todos los medicamentos." });
        }

    }
}
