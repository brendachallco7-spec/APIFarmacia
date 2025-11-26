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

    [HttpGet]
    public async Task<IActionResult> GetPresentaciones() => Ok(await _context.Presentaciones.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> CreatePresentacion([FromBody] PresentacionCreaDTO dto)
    {
        var pres = new Presentacion { Nombre = dto.Nombre };
        _context.Presentaciones.Add(pres);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Presentación creada correctamente." });
    }
}
