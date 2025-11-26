using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class PersonaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PersonaController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Personas activas
    [HttpGet]
    public async Task<IActionResult> GetPersonas()
    {
        return Ok(await _context.Personas
            .Where(x => x.Activo == true)
            .Include(x => x.Rol)
            .ToListAsync());
    }

    // GET: Buscar persona
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPersona(int id)
    {
        var persona = await _context.Personas
            .Include(x => x.Rol)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (persona == null) return NotFound();

        return Ok(persona);
    }

    // POST: Registrar usuario
    [HttpPost]
    public async Task<IActionResult> CreatePersona([FromBody] Persona persona)
    {
        persona.Password = BCrypt.Net.BCrypt.HashPassword(persona.Password);
        persona.Activo = true;

        _context.Personas.Add(persona);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Usuario creado correctamente." });
    }

    // PUT: Actualizar
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePersona(int id, [FromBody] Persona persona)
    {
        var dbPersona = await _context.Personas.FindAsync(id);

        if (dbPersona == null) return NotFound();

        dbPersona.Nombres = persona.Nombres;
        dbPersona.Apellidos = persona.Apellidos;
        dbPersona.Ci = persona.Ci;
        dbPersona.Correo = persona.Correo;
        dbPersona.Rol_Id = persona.Rol_Id;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Usuario actualizado." });
    }

    // DELETE: Eliminación lógica
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePersona(int id)
    {
        var persona = await _context.Personas.FindAsync(id);

        if (persona == null) return NotFound();

        persona.Activo = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Usuario eliminado lógicamente." });
    }

    // LOGIN
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _context.Personas
            .FirstOrDefaultAsync(x => x.Correo == dto.Correo && x.Activo == true);

        if (user == null)
            return Unauthorized(new { message = "Usuario no encontrado." });

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            return Unauthorized(new { message = "Contraseña incorrecta." });

        return Ok(new
        {
            message = "Login exitoso!",
            usuario = new { user.Id, user.Nombres, user.Apellidos, user.Correo }
        });
    }

    // LOGOUT (simple)
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Sesión cerrada." });
    }
}

public class LoginDto
{
    public string Correo { get; set; }
    public string Password { get; set; }
}
