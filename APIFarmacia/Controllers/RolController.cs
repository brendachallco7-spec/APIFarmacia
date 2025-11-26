using ApiFarmacia.Dto;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class RolController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public RolController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetRoles() => Ok(await _context.Roles.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRol(int id)
    {
        var rol = await _context.Roles.FindAsync(id);
        if (rol == null) return NotFound(new { message = "Rol no encontrado." });
        return Ok(rol);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRol([FromBody] RolCreaDTO rolDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var rol = new Rol { Nombre = rolDto.Nombre };
        _context.Roles.Add(rol);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Rol creado correctamente." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRol(int id, [FromBody] RolCreaDTO rolDto)
    {
        var rol = await _context.Roles.FindAsync(id);
        if (rol == null) return NotFound();
        rol.Nombre = rolDto.Nombre;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Rol actualizado." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRol(int id)
    {
        var rol = await _context.Roles.FindAsync(id);
        if (rol == null) return NotFound();
        _context.Roles.Remove(rol);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Rol eliminado." });
    }
}
