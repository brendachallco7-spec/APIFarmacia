using APIFarmacia.Data;
using APIFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoAlertaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TipoAlertaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var tipos = await _context.Tipo_Alertas.AsNoTracking().ToListAsync();
            return Ok(tipos);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TipoAlertaCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Prioridad < 1 || dto.Prioridad > 3)
                return BadRequest(new { message = "La prioridad debe estar entre 1 y 3." });

            var alerta = new Tipo_Alerta
            {
                Nombre = dto.Nombre.Trim(),
                Prioridad = dto.Prioridad
            };

            _context.Tipo_Alertas.Add(alerta);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tipo de alerta creada.", id = alerta.Id });
        }
    }
}
