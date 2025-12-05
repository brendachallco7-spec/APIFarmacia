using APIFarmacia.APIFarmacia;
using APIFarmacia.Data;
using APIFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthController(ApplicationDbContext context, IOptions<JwtSettings> jwtOptions)
        {
            _context = context;
            _jwtSettings = jwtOptions.Value;
        }

        // ==============================
        // POST: api/auth/register-cliente
        // Registro solo de CLIENTES
        // ==============================
        [HttpPost("register-cliente")]
        public async Task<IActionResult> RegisterCliente([FromBody] AuthRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validación extra de password (regla fuerte)
            var passwordError = ValidarPassword(dto.Password);
            if (passwordError != null)
                return BadRequest(new { message = passwordError });

            // Validar correo único
            var correoNormalizado = dto.Correo.Trim().ToLower();
            var existeCorreo = await _context.Personas
                .AnyAsync(p => p.Correo.ToLower() == correoNormalizado);
            if (existeCorreo)
                return BadRequest(new { message = "Ya existe una persona registrada con ese correo." });

            // Validar CI único
            var ciNormalizado = dto.Ci.Trim();
            var existeCi = await _context.Personas
                .AnyAsync(p => p.Ci == ciNormalizado);
            if (existeCi)
                return BadRequest(new { message = "Ya existe una persona registrada con ese CI." });

            // Buscar rol CLIENTE
            var rolCliente = await _context.Roles
                .FirstOrDefaultAsync(r => r.Nombre == "Cliente");

            if (rolCliente == null)
                return BadRequest(new { message = "No existe el rol 'Cliente' en el sistema. Debe crearse primero." });

            // IMPORTANTE: no permitir registro como Administrador ni otros roles aquí
            // Solo Cliente

            var persona = new Persona
            {
                Nombres = dto.Nombres.Trim(),
                Apellidos = dto.Apellidos.Trim(),
                Ci = ciNormalizado,
                Correo = correoNormalizado,
                Rol_Id = rolCliente.Id,
                Activo = true,
                Password = HashPassword(dto.Password) // Guardamos hash
            };

            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();

            // Opcional: devolver token directamente
            var token = GenerarJwtToken(persona);

            var response = new AuthResponseDTO
            {
                Token = token,
                NombreCompleto = $"{persona.Nombres} {persona.Apellidos}",
                Correo = persona.Correo,
                Rol = rolCliente.Nombre
            };

            return Ok(response);
        }

        // ==============================
        // POST: api/auth/login
        // ==============================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthLoginDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var correo = dto.Correo.Trim().ToLower();

            var persona = await _context.Personas
                .Include(p => p.Rol)
                .FirstOrDefaultAsync(p => p.Correo.ToLower() == correo && p.Activo);

            if (persona == null)
                return Unauthorized(new { message = "Credenciales inválidas." });

            var hashIngresado = HashPassword(dto.Password);

            // NUEVO: si la contraseña almacenada es BCrypt, la verificamos con BCrypt
            if (persona.Password.StartsWith("$2a$") || persona.Password.StartsWith("$2b$") || persona.Password.StartsWith("$2y$"))
            {
                bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, persona.Password);
                if (!ok)
                    return Unauthorized(new { message = "Credenciales inválidas." });

                // Si coincide, seguimos igual
            }
            else
            {
                // Método anterior (SHA256) – NO SE ELIMINA
                if (persona.Password != hashIngresado)
                    return Unauthorized(new { message = "Credenciales inválidas." });
            }


            var token = GenerarJwtToken(persona);

            var response = new AuthResponseDTO
            {
                Token = token,
                NombreCompleto = $"{persona.Nombres} {persona.Apellidos}",
                Correo = persona.Correo,
                Rol = persona.Rol.Nombre
            };

            return Ok(response);
        }

        // ==============================
        // Helpers
        // ==============================

        private string? ValidarPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "La contraseña es obligatoria.";

            // Mínimo 8, al menos 1 mayúscula, 1 símbolo especial, sin espacios
            var regex = new Regex(@"^(?=.*[A-Z])(?=.*[!@#$%^&*()_+\-=\[\]{};':" + "\"\\\\|,.<>/?]).{8,}$");

            if (!regex.IsMatch(password))
            {
                return "La contraseña debe tener al menos 8 caracteres, " +
                       "contener al menos una letra mayúscula y un símbolo especial.";
            }

            if (password.Contains(' '))
                return "La contraseña no puede contener espacios.";

            return null;
        }

        private string HashPassword(string password)
        {
            // Hash SHA256 simple (para proyecto académico está bien)
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private string GenerarJwtToken(Persona persona)
        {
            var handler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Key);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, persona.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, persona.Correo),
                new Claim("nombreCompleto", $"{persona.Nombres} {persona.Apellidos}"),
                new Claim(ClaimTypes.Role, persona.Rol.Nombre)
            };

            var credenciales = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            );

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = credenciales
            };

            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }
    }
}
