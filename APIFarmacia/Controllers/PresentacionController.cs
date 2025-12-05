using ApiFarmacia.Dto;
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
    public class PresentacionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PresentacionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPresentaciones()
        {
            var presentaciones = await _context.Presentaciones.AsNoTracking().ToListAsync();
            return Ok(presentaciones);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePresentacion([FromBody] PresentacionCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!EsNombreValido(dto.Nombre))
                return BadRequest(new { message = "El nombre de la presentación solo puede contener letras y espacios." });

            var existe = await _context.Presentaciones
                .AnyAsync(p => p.Nombre.ToLower() == dto.Nombre.Trim().ToLower());

            if (existe)
                return BadRequest(new { message = "Ya existe una presentación con ese nombre." });

            var pres = new Presentacion { Nombre = dto.Nombre.Trim() };
            _context.Presentaciones.Add(pres);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Presentación creada correctamente.", id = pres.Id });
        }

        private bool EsNombreValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            var regex = new Regex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$");
            return regex.IsMatch(nombre.Trim());
        }
    }
}
