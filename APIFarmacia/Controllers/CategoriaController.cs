using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class CategoriaController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public CategoriaController(ApplicationDbContext context) => _context = context;

    // ===============================
    // GET: api/categoria
    // ===============================
    [HttpGet]
    public async Task<IActionResult> GetCategorias()
    {
        var categorias = await _context.Categorias
            .Select(c => new
            {
                c.Id,
                c.Nombre
            })
            .ToListAsync();

        return Ok(categorias);
    }

    // ===============================
    // GET: api/categoria/5
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategoria(int id)
    {
        var categoria = await _context.Categorias
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.Nombre
            })
            .FirstOrDefaultAsync();

        if (categoria == null)
            return NotFound(new { message = "Categoría no encontrada." });

        return Ok(categoria);
    }

    // ===============================
    // POST: api/categoria
    // ===============================
    [HttpPost]
    public async Task<IActionResult> CreateCategoria([FromBody] CategoriaCreaDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoria = new Categoria
        {
            Nombre = dto.Nombre
        };

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Categoría creada correctamente." });
    }

    // ===============================
    // PUT: api/categoria/5
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategoria(int id, [FromBody] CategoriaCreaDTO dto)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
            return NotFound(new { message = "Categoría no encontrada." });

        categoria.Nombre = dto.Nombre;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Categoría actualizada correctamente." });
    }

    // ===============================
    // DELETE: api/categoria/5
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
            return NotFound(new { message = "Categoría no encontrada." });

        _context.Categorias.Remove(categoria); // Si quieres eliminación física
        // Si deseas eliminación lógica, agrega un campo Activo y haz: categoria.Activo = false;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Categoría eliminada correctamente." });
    }
}
