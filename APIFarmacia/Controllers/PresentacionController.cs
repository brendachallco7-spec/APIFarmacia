using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class PresentacionController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public PresentacionController(ApplicationDbContext context) => _context = context;

    // ===============================
    // GET: api/presentacion
    // ===============================
    [HttpGet]
    public async Task<IActionResult> GetPresentaciones()
    {
        var presentaciones = await _context.Presentaciones
            .Select(p => new
            {
                p.Id,
                p.Nombre
            })
            .ToListAsync();
        return Ok(presentaciones);
    }

    // ===============================
    // GET: api/presentacion/5
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPresentacion(int id)
    {
        var presentacion = await _context.Presentaciones
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Nombre
            })
            .FirstOrDefaultAsync();

        if (presentacion == null)
            return NotFound(new { message = "Presentación no encontrada." });

        return Ok(presentacion);
    }

    // ===============================
    // POST: api/presentacion
    // ===============================
    [HttpPost]
    public async Task<IActionResult> CreatePresentacion([FromBody] PresentacionCreaDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var presentacion = new Presentacion
        {
            Nombre = dto.Nombre
        };

        _context.Presentaciones.Add(presentacion);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Presentación creada correctamente." });
    }

    // ===============================
    // PUT: api/presentacion/5
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePresentacion(int id, [FromBody] PresentacionCreaDTO dto)
    {
        var presentacion = await _context.Presentaciones.FindAsync(id);
        if (presentacion == null)
            return NotFound(new { message = "Presentación no encontrada." });

        presentacion.Nombre = dto.Nombre;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Presentación actualizada correctamente." });
    }

    // ===============================
    // DELETE: api/presentacion/5
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePresentacion(int id)
    {
        var presentacion = await _context.Presentaciones.FindAsync(id);
        if (presentacion == null)
            return NotFound(new { message = "Presentación no encontrada." });

        _context.Presentaciones.Remove(presentacion); // Eliminación física
        await _context.SaveChangesAsync();

        return Ok(new { message = "Presentación eliminada correctamente." });
    }
}
