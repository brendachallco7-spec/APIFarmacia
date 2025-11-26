using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
    public async Task<IActionResult> Get()
    {
        return Ok(await _context.Laboratorios.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Laboratorio lab)
    {
        _context.Laboratorios.Add(lab);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Laboratorio creado." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Laboratorio lab)
    {
        var db = await _context.Laboratorios.FindAsync(id);
        if (db == null) return NotFound();

        db.Nombre = lab.Nombre;
        db.Pais_Origen = lab.Pais_Origen;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Laboratorio actualizado." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var db = await _context.Laboratorios.FindAsync(id);
        if (db == null) return NotFound();

        _context.Laboratorios.Remove(db);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Laboratorio eliminado." });
    }
}
