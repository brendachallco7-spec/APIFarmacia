using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class MedicamentoController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MedicamentoController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _context.Medicamentos
            .Include(x => x.Laboratorio)
            .Include(x => x.Categoria)
            .Include(x => x.Presentacion)
            .ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var med = await _context.Medicamentos
            .Include(x => x.Laboratorio)
            .Include(x => x.Categoria)
            .Include(x => x.Presentacion)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (med == null) return NotFound();

        return Ok(med);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Medicamento m)
    {
        _context.Medicamentos.Add(m);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Medicamento creado." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Medicamento m)
    {
        var db = await _context.Medicamentos.FindAsync(id);
        if (db == null) return NotFound();

        db.Nombre_Comercial = m.Nombre_Comercial;
        db.Nombre_Generico = m.Nombre_Generico;
        db.Codigo_Barras = m.Codigo_Barras;
        db.Descripcion = m.Descripcion;
        db.Stock_Actual = m.Stock_Actual;
        db.Stock_Minimo = m.Stock_Minimo;
        db.Fecha_Vencimiento = m.Fecha_Vencimiento;
        db.Precio_Lista = m.Precio_Lista;
        db.Requiere_Receta = m.Requiere_Receta;
        db.Laboratorio_Id = m.Laboratorio_Id;
        db.Categoria_Id = m.Categoria_Id;
        db.Presentacion_Id = m.Presentacion_Id;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Medicamento actualizado." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var db = await _context.Medicamentos.FindAsync(id);
        if (db == null) return NotFound();

        _context.Medicamentos.Remove(db);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Medicamento eliminado." });
    }

    // Búsqueda
    [HttpGet("buscar/{texto}")]
    public async Task<IActionResult> Buscar(string texto)
    {
        return Ok(await _context.Medicamentos
            .Where(x => x.Nombre_Comercial.Contains(texto) || x.Nombre_Generico.Contains(texto))
            .ToListAsync());
    }

    // Stock crítico
    [HttpGet("stock/critico")]
    public async Task<IActionResult> StockCritico()
    {
        return Ok(await _context.Medicamentos
            .Where(x => x.Stock_Actual <= x.Stock_Minimo)
            .ToListAsync());
    }
}
