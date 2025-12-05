using APIFarmacia.Data;
using APIFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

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
            var metodos = await _context.MetodosPago.AsNoTracking().ToListAsync();
            return Ok(metodos);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MetodoPagoCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!EsNombreValido(dto.Nombre))
                return BadRequest(new { message = "El nombre del mÈtodo de pago solo puede contener letras y espacios." });

            var existe = await _context.MetodosPago
                .AnyAsync(m => m.Nombre.ToLower() == dto.Nombre.Trim().ToLower());

            if (existe)
                return BadRequest(new { message = "Ya existe un mÈtodo de pago con ese nombre." });

            var metodo = new Metodo_Pago { Nombre = dto.Nombre.Trim() };
            _context.MetodosPago.Add(metodo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "MÈtodo de pago creado exitosamente.", id = metodo.Id });
        }

        private bool EsNombreValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            var regex = new Regex(@"^[A-Za-z¡…Õ”⁄‹—·ÈÌÛ˙¸Ò ]+$");
            return regex.IsMatch(nombre.Trim());
        }
    }
}
