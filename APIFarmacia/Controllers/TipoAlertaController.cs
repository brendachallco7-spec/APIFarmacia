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
            // Aquí fallaba antes porque faltaba el DbSet en el contexto
            return Ok(await _context.Tipo_Alertas.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TipoAlertaCreaDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var alerta = new Tipo_Alerta
            {
                Nombre = dto.Nombre,
                Prioridad = dto.Prioridad
            };

            _context.Tipo_Alertas.Add(alerta);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Tipo Alerta creada" });
        }
    }
}