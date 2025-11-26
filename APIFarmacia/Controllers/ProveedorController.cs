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

    // ===============================
    // GET: api/proveedor
    // ===============================
    [HttpGet]
    public async Task<IActionResult> GetProveedores()
    {
        var proveedores = await _context.Proveedores
            .Select(p => new
            {
                p.Id,
                p.Razon_Social,
                p.Nit,
                p.Telefono,
                p.Correo
            })
            .ToListAsync();
        return Ok(proveedores);
    }

    // ===============================
    // GET: api/proveedor/5
    // ===============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProveedor(int id)
    {
        var proveedor = await _context.Proveedores
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Razon_Social,
                p.Nit,
                p.Telefono,
                p.Correo
            })
            .FirstOrDefaultAsync();

        if (proveedor == null)
            return NotFound(new { message = "Proveedor no encontrado." });

        return Ok(proveedor);
    }

    // ===============================
    // POST: api/proveedor
    // ===============================
    [HttpPost]
    public async Task<IActionResult> CreateProveedor([FromBody] ProveedorCreaDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var proveedor = new Proveedor
        {
            Razon_Social = dto.RazonSocial,
            Nit = dto.Nit,
            Telefono = dto.Telefono,
            Correo = dto.Correo
        };

        _context.Proveedores.Add(proveedor);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Proveedor creado correctamente." });
    }

    // ===============================
    // PUT: api/proveedor/5
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProveedor(int id, [FromBody] ProveedorCreaDTO dto)
    {
        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor == null)
            return NotFound(new { message = "Proveedor no encontrado." });

        proveedor.Razon_Social = dto.RazonSocial;
        proveedor.Nit = dto.Nit;
        proveedor.Telefono = dto.Telefono;
        proveedor.Correo = dto.Correo;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Proveedor actualizado correctamente." });
    }

    // ===============================
    // DELETE: api/proveedor/5
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProveedor(int id)
    {
        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor == null)
            return NotFound(new { message = "Proveedor no encontrado." });

        _context.Proveedores.Remove(proveedor); // Eliminación física
        await _context.SaveChangesAsync();

        return Ok(new { message = "Proveedor eliminado correctamente." });
    }
}
