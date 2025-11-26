using ApiFarmacia.Dto;
using APIFarmacia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class CategoriaController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public CategoriaController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetCategorias() => Ok(await _context.Categorias.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> CreateCategoria([FromBody] CategoriaCreaDTO dto)
    {
        var cat = new Categoria { Nombre = dto.Nombre };
        _context.Categorias.Add(cat);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Categoría creada correctamente." });
    }
}
