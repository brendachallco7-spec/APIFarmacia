using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
    public async Task<IActionResult> Get()
    {
        return Ok(await _context.Categorias.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Categoria cat)
    {
        _context.Categorias.Add(cat);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Categoría creada." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Categoria cat)
    {
        var db = await _context.Categorias.FindAsync(id);
        if (db == null) return NotFound();

        db.Nombre = cat.Nombre;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Categoría actualizada." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var db = await _context.Categorias.FindAsync(id);
        if (db == null) return NotFound();

        _context.Categorias.Remove(db);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Categoría eliminada." });
    }
}
