using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
    public async Task<IActionResult> Get()
    {
        return Ok(await _context.Presentaciones.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Presentacion p)
    {
        _context.Presentaciones.Add(p);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Presentación creada." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Presentacion p)
    {
        var db = await _context.Presentaciones.FindAsync(id);
        if (db == null) return NotFound();

        db.Nombre = p.Nombre;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Presentación actualizada." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var db = await _context.Presentaciones.FindAsync(id);
        if (db == null) return NotFound();

        _context.Presentaciones.Remove(db);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Presentación eliminada." });
    }
}
