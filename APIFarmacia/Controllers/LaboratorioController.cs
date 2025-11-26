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

    [HttpGet]
    public async Task<IActionResult> GetLaboratorios() => Ok(await _context.Laboratorios.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> CreateLaboratorio([FromBody] LaboratorioCreaDTO dto)
    {
        var lab = new Laboratorio { Nombre = dto.Nombre, Pais_Origen = dto.PaisOrigen };
        _context.Laboratorios.Add(lab);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Laboratorio creado correctamente." });
    }
}
