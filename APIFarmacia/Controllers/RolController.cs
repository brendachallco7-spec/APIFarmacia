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
    public class RolController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RolController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _context.Roles
                .Include(r => r.Personas)
                .AsNoTracking()
                .Select(r => new
                {
                    r.Id,
                    r.Nombre,
                    Personas = r.Personas.Select(p => new
                    {
                        p.Id,
                        p.Nombres,
                        p.Apellidos,
                        p.Ci,
                        p.Correo,
                        p.Activo
                    }).ToList()
                })
                .ToListAsync();

            return Ok(roles);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRol(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var rol = await _context.Roles
                .Include(r => r.Personas)
                .Where(r => r.Id == id)
                .AsNoTracking()
                .Select(r => new
                {
                    r.Id,
                    r.Nombre,
                    Personas = r.Personas.Select(p => new
                    {
                        p.Id,
                        p.Nombres,
                        p.Apellidos,
                        p.Ci,
                        p.Correo,
                        p.Activo
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (rol == null)
                return NotFound(new { message = "Rol no encontrado." });

            return Ok(rol);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRol([FromBody] RolCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!NombreValido(dto.Nombre))
                return BadRequest(new { message = "El nombre del rol solo puede contener letras y espacios." });

            var existe = await _context.Roles
                .AnyAsync(r => r.Nombre.ToLower() == dto.Nombre.Trim().ToLower());

            if (existe)
                return BadRequest(new { message = "Ya existe un rol con ese nombre." });

            var rol = new Rol
            {
                Nombre = dto.Nombre.Trim()
            };

            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol creado correctamente.", id = rol.Id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRol(int id, [FromBody] RolCreaDTO dto)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var rol = await _context.Roles.FindAsync(id);
            if (rol == null)
                return NotFound(new { message = "Rol no encontrado." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!NombreValido(dto.Nombre))
                return BadRequest(new { message = "El nombre del rol solo puede contener letras y espacios." });

            // No permitir renombrar algo a "Administrador" si ya existe otro admin
            if (dto.Nombre.Trim() == "Administrador" && rol.Nombre != "Administrador")
            {
                var yaExisteAdmin = await _context.Roles
                    .AnyAsync(r => r.Nombre == "Administrador" && r.Id != rol.Id);

                if (yaExisteAdmin)
                    return BadRequest(new { message = "Ya existe un rol 'Administrador'." });
            }

            rol.Nombre = dto.Nombre.Trim();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol actualizado correctamente." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var rol = await _context.Roles
                .Include(r => r.Personas)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rol == null)
                return NotFound(new { message = "Rol no encontrado." });

            if (rol.Nombre == "Administrador")
                return BadRequest(new { message = "No se puede eliminar el rol 'Administrador'." });

            if (rol.Personas.Any())
                return BadRequest(new { message = "No se puede eliminar un rol que tiene personas asociadas." });

            _context.Roles.Remove(rol);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol eliminado correctamente." });
        }

        private bool NombreValido(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return false;
            var regex = new Regex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$");
            return regex.IsMatch(texto.Trim());
        }
    }
}
