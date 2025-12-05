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
    public class CategoriaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategorias()
        {
            var categorias = await _context.Categorias.AsNoTracking().ToListAsync();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategoria([FromBody] CategoriaCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!EsNombreValido(dto.Nombre))
                return BadRequest(new { message = "El nombre de la categoría solo puede contener letras y espacios." });

            var existe = await _context.Categorias
                .AnyAsync(c => c.Nombre.ToLower() == dto.Nombre.Trim().ToLower());

            if (existe)
                return BadRequest(new { message = "Ya existe una categoría con ese nombre." });

            var cat = new Categoria { Nombre = dto.Nombre.Trim() };
            _context.Categorias.Add(cat);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Categoría creada correctamente.", id = cat.Id });
        }

        private bool EsNombreValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;
            var regex = new Regex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$");
            return regex.IsMatch(nombre.Trim());
        }
    }
}
