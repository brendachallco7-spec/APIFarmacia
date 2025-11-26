using APIFarmacia.Models; // ✅ Aquí está tu clase Persona
using ApiFarmacia.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[Route("api/[controller]")]
[ApiController]
public class PersonaController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public PersonaController(ApplicationDbContext context) => _context = context;

    // ===============================
    // GET: api/persona
    // ===============================
    [HttpGet]
    public async Task<IActionResult> GetPersonas()
    {
        var personas = await _context.Personas
            .Include(p => p.Rol) // Mostrar rol asociado
            .Select(p => new
            {
                p.Id,
                p.Nombres,
                p.Apellidos,
                p.Ci,
                p.Correo,
                p.Activo,
                Rol = new
                {
                    p.Rol.Id,
                    p.Rol.Nombre
                }
            })
            .ToListAsync();

        return Ok(personas);
    }

    // ===============================
    // GET: api/persona/5
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPersona(int id)
    {
        var persona = await _context.Personas
            .Include(p => p.Rol)
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Nombres,
                p.Apellidos,
                p.Ci,
                p.Correo,
                p.Activo,
                Rol = new
                {
                    p.Rol.Id,
                    p.Rol.Nombre
                }
            })
            .FirstOrDefaultAsync();

        if (persona == null)
            return NotFound(new { message = "Persona no encontrada." });

        return Ok(persona);
    }

    // ===============================
    // POST: api/persona
    // ===============================
    [HttpPost]
    public async Task<IActionResult> CreatePersona([FromBody] PersonaCreaDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var rol = await _context.Roles.FindAsync(dto.Rol_Id);
        if (rol == null)
            return BadRequest(new { message = "El rol especificado no existe." });

        var persona = new Persona
        {
            Nombres = dto.Nombres,
            Apellidos = dto.Apellidos,
            Ci = dto.Ci,
            Correo = dto.Correo,
            Password = dto.Password,
            Rol_Id = dto.Rol_Id,
            Activo = true
        };

        _context.Personas.Add(persona);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Persona creada correctamente." });
    }

    // ===============================
    // PUT: api/persona/5
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePersona(int id, [FromBody] PersonaCreaDTO dto)
    {
        var persona = await _context.Personas.FindAsync(id);
        if (persona == null)
            return NotFound(new { message = "Persona no encontrada." });

        var rol = await _context.Roles.FindAsync(dto.Rol_Id);
        if (rol == null)
            return BadRequest(new { message = "El rol especificado no existe." });

        persona.Nombres = dto.Nombres;
        persona.Apellidos = dto.Apellidos;
        persona.Ci = dto.Ci;
        persona.Correo = dto.Correo;
        persona.Password = dto.Password;
        persona.Rol_Id = dto.Rol_Id;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Persona actualizada correctamente." });
    }

    // ===============================
    // DELETE: api/persona/5
    // Eliminación lógica
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePersona(int id)
    {
        var persona = await _context.Personas.FindAsync(id);
        if (persona == null)
            return NotFound(new { message = "Persona no encontrada." });

        persona.Activo = false; // Eliminación lógica
        await _context.SaveChangesAsync();

        return Ok(new { message = "Persona desactivada (eliminación lógica)." });
    }
}
