using APIFarmacia.Dto;     // Namespace correcto
using APIFarmacia.Models;  // Namespace correcto
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MetodoPagoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MetodoPagoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.MetodosPago.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MetodoPagoCreaDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var metodo = new Metodo_Pago { Nombre = dto.Nombre };
            _context.MetodosPago.Add(metodo);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Creado exitosamente" });
        }

        // Agrega PUT y DELETE si los necesitas, siguiendo este patrón
    }
}