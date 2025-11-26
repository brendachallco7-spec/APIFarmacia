using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
    public async Task<IActionResult> Get()
    {
        return Ok(await _context.Proveedores.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Proveedor p)
    {
        _context.Proveedores.Add(p);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Proveedor creado." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Proveedor p)
    {
        var db = await _context.Proveedores.FindAsync(id);
        if (db == null) return NotFound();

        db.Razon_Social = p.Razon_Social;
        db.Nit = p.Nit;
        db.Telefono = p.Telefono;
        db.Correo = p.Correo;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Proveedor actualizado." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var db = await _context.Proveedores.FindAsync(id);
        if (db == null) return NotFound();

        _context.Proveedores.Remove(db);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Proveedor eliminado." });
    }
}
