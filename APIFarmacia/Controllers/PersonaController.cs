using ApiFarmacia.Dto;
using APIFarmacia.Data;
using APIFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PersonaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPersonas()
        {
            var personas = await _context.Personas
                .Include(p => p.Rol)
                .AsNoTracking()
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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPersona(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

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

        [HttpPost]
        public async Task<IActionResult> CreatePersona([FromBody] PersonaCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var error = await ValidarPersonaDto(dto, null);
            if (error != null)
                return BadRequest(new { message = error });

            var persona = new Persona
            {
                Nombres = dto.Nombres.Trim(),
                Apellidos = dto.Apellidos.Trim(),
                Ci = dto.Ci.Trim(),
                Correo = dto.Correo.Trim(),
                Rol_Id = dto.Rol_Id,
                Activo = dto.Activo,
                // Password se gestionará en AuthController (hash), aquí no tocamos
                Password = string.Empty
            };

            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Persona creada correctamente.", id = persona.Id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePersona(int id, [FromBody] PersonaCreaDTO dto)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var persona = await _context.Personas.FindAsync(id);
            if (persona == null)
                return NotFound(new { message = "Persona no encontrada." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var error = await ValidarPersonaDto(dto, id);
            if (error != null)
                return BadRequest(new { message = error });

            persona.Nombres = dto.Nombres.Trim();
            persona.Apellidos = dto.Apellidos.Trim();
            persona.Ci = dto.Ci.Trim();
            persona.Correo = dto.Correo.Trim();
            persona.Rol_Id = dto.Rol_Id;
            persona.Activo = dto.Activo;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Persona actualizada correctamente." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePersona(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var persona = await _context.Personas
                .Include(p => p.Rol)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (persona == null)
                return NotFound(new { message = "Persona no encontrada." });

            // Evitar dejar el sistema sin administrador
            if (persona.Rol.Nombre == "Administrador")
            {
                var otrosAdminsActivos = await _context.Personas
                    .Include(p => p.Rol)
                    .AnyAsync(p => p.Id != persona.Id && p.Activo && p.Rol.Nombre == "Administrador");

                if (!otrosAdminsActivos)
                    return BadRequest(new { message = "No se puede desactivar/eliminar al único administrador del sistema." });
            }

            persona.Activo = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Persona desactivada (eliminación lógica)." });
        }

        // -------------------
        // Validaciones internas
        // -------------------
        private async Task<string?> ValidarPersonaDto(PersonaCreaDTO dto, int? idEditar)
        {
            // Rol válido
            var rol = await _context.Roles.FindAsync(dto.Rol_Id);
            if (rol == null)
                return "El rol especificado no existe.";

            // Nombres/apellidos sin números
            if (!NombreValido(dto.Nombres) || !NombreValido(dto.Apellidos))
                return "Los nombres y apellidos solo pueden contener letras y espacios.";

            // CI solo números
            if (!Regex.IsMatch(dto.Ci.Trim(), @"^[0-9]+$"))
                return "El número de CI solo puede contener dígitos.";

            // Correo válido
            if (!Regex.IsMatch(dto.Correo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "El correo no tiene un formato válido.";

            // Unicidad de CI
            var existeCi = await _context.Personas
                .AnyAsync(p => p.Ci == dto.Ci.Trim() &&
                               (!idEditar.HasValue || p.Id != idEditar.Value));
            if (existeCi)
                return "Ya existe una persona con ese CI.";

            // Unicidad de correo
            var existeCorreo = await _context.Personas
                .AnyAsync(p => p.Correo.ToLower() == dto.Correo.Trim().ToLower() &&
                               (!idEditar.HasValue || p.Id != idEditar.Value));
            if (existeCorreo)
                return "Ya existe una persona con ese correo.";

            // Solo un administrador activo
            if (rol.Nombre == "Administrador")
            {
                var existeOtroAdmin = await _context.Personas
                    .Include(p => p.Rol)
                    .AnyAsync(p => p.Activo &&
                                   p.Rol.Nombre == "Administrador" &&
                                   (!idEditar.HasValue || p.Id != idEditar.Value));

                if (existeOtroAdmin)
                    return "Ya existe un administrador activo en el sistema. Solo puede haber uno.";
            }

            return null;
        }

        private bool NombreValido(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return false;
            var regex = new Regex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$");
            return regex.IsMatch(texto.Trim());
        }
    }
}
