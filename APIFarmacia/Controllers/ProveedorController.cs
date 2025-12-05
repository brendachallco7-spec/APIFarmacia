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
    public class ProveedorController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProveedorController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProveedores()
        {
            var proveedores = await _context.Proveedores.AsNoTracking().ToListAsync();
            return Ok(proveedores);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProveedor([FromBody] ProveedorCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var error = await ValidarProveedorDto(dto);
            if (error != null)
                return BadRequest(new { message = error });

            var prov = new Proveedor
            {
                Razon_Social = dto.RazonSocial.Trim(),
                Nit = dto.Nit.Trim(),
                Telefono = dto.Telefono?.Trim(),
                Correo = dto.Correo?.Trim()
            };

            _context.Proveedores.Add(prov);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Proveedor creado correctamente.", id = prov.Id });
        }

        private async Task<string?> ValidarProveedorDto(ProveedorCreaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RazonSocial))
                return "La razón social es obligatoria.";

            if (!Regex.IsMatch(dto.RazonSocial.Trim(), @"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,&-]+$"))
                return "La razón social contiene caracteres inválidos.";

            if (!Regex.IsMatch(dto.Nit.Trim(), @"^[0-9]+$"))
                return "El NIT solo puede contener dígitos.";

            if (!string.IsNullOrWhiteSpace(dto.Telefono) &&
                !Regex.IsMatch(dto.Telefono.Trim(), @"^[0-9]+$"))
                return "El teléfono solo puede contener dígitos.";

            if (!string.IsNullOrWhiteSpace(dto.Correo) &&
                !Regex.IsMatch(dto.Correo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "El correo del proveedor no tiene un formato válido.";

            var existeNit = await _context.Proveedores
                .AnyAsync(p => p.Nit == dto.Nit.Trim());

            if (existeNit)
                return "Ya existe un proveedor con ese NIT.";

            return null;
        }
    }
}
