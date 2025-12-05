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
    public class LaboratorioController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LaboratorioController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLaboratorios()
        {
            var labs = await _context.Laboratorios.AsNoTracking().ToListAsync();
            return Ok(labs);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLaboratorio([FromBody] LaboratorioCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!EsNombreValido(dto.Nombre))
                return BadRequest(new { message = "El nombre del laboratorio solo puede contener letras y espacios." });

            var existe = await _context.Laboratorios
                .AnyAsync(l => l.Nombre.ToLower() == dto.Nombre.Trim().ToLower());

            if (existe)
                return BadRequest(new { message = "Ya existe un laboratorio con ese nombre." });

            var lab = new Laboratorio { Nombre = dto.Nombre.Trim() };
            _context.Laboratorios.Add(lab);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Laboratorio creado correctamente.", id = lab.Id });
        }

        private bool EsNombreValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            var regex = new Regex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$");
            return regex.IsMatch(nombre.Trim());
        }
    }
}
