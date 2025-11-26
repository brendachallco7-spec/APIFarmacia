using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiFarmacia.Controllers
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

        // ============================
        // GET: api/rol
        // ============================
        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _context.Roles
                .Include(r => r.Personas)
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

        // ============================
        // GET: api/rol/5
        // ============================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRol(int id)
        {
            var rol = await _context.Roles
                .Include(r => r.Personas)
                .Where(r => r.Id == id)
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

        // ============================
        // POST: api/rol
        // ============================
        [HttpPost]
        public async Task<IActionResult> CreateRol([FromBody] RolCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var rol = new Rol
            {
                Nombre = dto.Nombre
                // NO inicialices Personas aquí
            };

            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol creado correctamente." });
        }



        // ============================
        // PUT: api/rol/5
        // ============================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRol(int id, [FromBody] RolCreaDTO dto)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null)
                return NotFound(new { message = "Rol no encontrado." });

            rol.Nombre = dto.Nombre;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol actualizado correctamente." });
        }

        // ============================
        // DELETE: api/rol/5
        // ============================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null)
                return NotFound(new { message = "Rol no encontrado." });

            _context.Roles.Remove(rol);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rol eliminado correctamente." });
        }
    }
}
