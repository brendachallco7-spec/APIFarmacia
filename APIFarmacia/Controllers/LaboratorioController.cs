using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class LaboratorioController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public LaboratorioController(ApplicationDbContext context) => _context = context;

    // ===============================
    // GET: api/laboratorio
    // ===============================
    [HttpGet]
    public async Task<IActionResult> GetLaboratorios()
    {
        var laboratorios = await _context.Laboratorios
            .Select(l => new
            {
                l.Id,
                l.Nombre,
                l.Pais_Origen
            })
            .ToListAsync();
        return Ok(laboratorios);
    }

    // ===============================
    // GET: api/laboratorio/5
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetLaboratorio(int id)
    {
        var laboratorio = await _context.Laboratorios
            .Where(l => l.Id == id)
            .Select(l => new
            {
                l.Id,
                l.Nombre,
                l.Pais_Origen
            })
            .FirstOrDefaultAsync();

        if (laboratorio == null)
            return NotFound(new { message = "Laboratorio no encontrado." });

        return Ok(laboratorio);
    }

    // ===============================
    // POST: api/laboratorio
    // ===============================
    [HttpPost]
    public async Task<IActionResult> CreateLaboratorio([FromBody] LaboratorioCreaDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var laboratorio = new Laboratorio
        {
            Nombre = dto.Nombre,
            Pais_Origen = dto.PaisOrigen
        };

        _context.Laboratorios.Add(laboratorio);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Laboratorio creado correctamente." });
    }

    // ===============================
    // PUT: api/laboratorio/5
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLaboratorio(int id, [FromBody] LaboratorioCreaDTO dto)
    {
        var laboratorio = await _context.Laboratorios.FindAsync(id);
        if (laboratorio == null)
            return NotFound(new { message = "Laboratorio no encontrado." });

        laboratorio.Nombre = dto.Nombre;
        laboratorio.Pais_Origen = dto.PaisOrigen;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Laboratorio actualizado correctamente." });
    }

    // ===============================
    // DELETE: api/laboratorio/5
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLaboratorio(int id)
    {
        var laboratorio = await _context.Laboratorios.FindAsync(id);
        if (laboratorio == null)
            return NotFound(new { message = "Laboratorio no encontrado." });

        _context.Laboratorios.Remove(laboratorio); // Eliminación física
        await _context.SaveChangesAsync();

        return Ok(new { message = "Laboratorio eliminado correctamente." });
    }
}
