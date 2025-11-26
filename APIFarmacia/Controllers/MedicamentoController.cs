using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIFarmacia.Models;
using ApiFarmacia.Dto;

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
    public async Task<IActionResult> GetMedicamentos()
    {
        var lista = await _context.Medicamentos.ToListAsync();
        return Ok(lista);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMedicamento(int id)
    {
        var med = await _context.Medicamentos.FindAsync(id);
        if (med == null) return NotFound(new { message = "Medicamento no encontrado." });
        return Ok(med);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMedicamento([FromBody] MedicamentoCreaDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var med = new Medicamento
        {
            Nombre_Comercial = dto.Nombre_Comercial,
            Nombre_Generico = dto.Nombre_Generico,
            Codigo_Barras = dto.Codigo_Barras,
            Descripcion = dto.Descripcion,
            Stock_Actual = dto.Stock_Actual,
            Stock_Minimo = dto.Stock_Minimo,
            Fecha_Vencimiento = dto.Fecha_Vencimiento,
            Precio_Lista = dto.Precio_Lista,
            Requiere_Receta = dto.Requiere_Receta,
            Laboratorio_Id = dto.Laboratorio_Id,
            Categoria_Id = dto.Categoria_Id,
            Presentacion_Id = dto.Presentacion_Id
        };

        _context.Medicamentos.Add(med);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Medicamento creado correctamente.", id = med.Id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMedicamento(int id, [FromBody] MedicamentoCreaDTO dto)
    {
        var med = await _context.Medicamentos.FindAsync(id);
        if (med == null) return NotFound();

        med.Nombre_Comercial = dto.Nombre_Comercial;
        med.Nombre_Generico = dto.Nombre_Generico;
        med.Codigo_Barras = dto.Codigo_Barras;
        med.Descripcion = dto.Descripcion;
        med.Stock_Actual = dto.Stock_Actual;
        med.Stock_Minimo = dto.Stock_Minimo;
        med.Fecha_Vencimiento = dto.Fecha_Vencimiento;
        med.Precio_Lista = dto.Precio_Lista;
        med.Requiere_Receta = dto.Requiere_Receta;
        med.Laboratorio_Id = dto.Laboratorio_Id;
        med.Categoria_Id = dto.Categoria_Id;
        med.Presentacion_Id = dto.Presentacion_Id;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Medicamento actualizado." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMedicamento(int id)
    {
        var med = await _context.Medicamentos.FindAsync(id);
        if (med == null) return NotFound();

        _context.Medicamentos.Remove(med);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Medicamento eliminado." });
    }
}
