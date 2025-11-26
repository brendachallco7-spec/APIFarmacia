using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class ProveedorController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public ProveedorController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetProveedores() => Ok(await _context.Proveedores.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> CreateProveedor([FromBody] ProveedorCreaDTO dto)
    {
        var prov = new Proveedor
        {
            Razon_Social = dto.RazonSocial,
            Nit = dto.Nit,
            Telefono = dto.Telefono,
            Correo = dto.Correo
        };
        _context.Proveedores.Add(prov);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Proveedor creado correctamente." });
    }
}
