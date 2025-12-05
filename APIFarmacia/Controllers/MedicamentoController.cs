using ApiFarmacia.Dto;
using APIFarmacia.Data;
using APIFarmacia.Dto;
using APIFarmacia.Models;
using APIFarmacia.Services;   // 👈 IMPORTANTE: para AlertasService
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace APIFarmacia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicamentoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MedicamentoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =============================================
        // GET: api/Medicamento
        // =============================================
        [HttpGet]
        public async Task<IActionResult> GetMedicamentos()
        {
            var lista = await _context.Medicamentos
                .AsNoTracking()
                .ToListAsync();

            return Ok(lista);
        }

        // =============================================
        // GET: api/Medicamento/5
        // =============================================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMedicamento(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var med = await _context.Medicamentos.FindAsync(id);
            if (med == null)
                return NotFound(new { message = "Medicamento no encontrado." });

            return Ok(med);
        }

        // =============================================
        // POST: api/Medicamento  (CREAR + ALERTAS)
        // =============================================
        [HttpPost]
        public async Task<IActionResult> CreateMedicamento([FromBody] MedicamentoCreaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var errorMsg = await ValidarMedicamentoDto(dto, null);
            if (errorMsg != null)
                return BadRequest(new { message = errorMsg });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var med = new Medicamento
                {
                    Nombre_Comercial = dto.Nombre_Comercial.Trim(),
                    Nombre_Generico = dto.Nombre_Generico?.Trim(),
                    Codigo_Barras = dto.Codigo_Barras.Trim(),
                    Descripcion = dto.Descripcion?.Trim(),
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
                // Primero guardamos para que tenga Id
                await _context.SaveChangesAsync();

                // 🔔 Evaluar alertas automáticas para este medicamento
                await AlertasService.EvaluarAlertasDeMedicamentoAsync(_context, med);

                // Guardamos posibles alertas nuevas / cerradas
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { message = "Medicamento creado correctamente.", id = med.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { error = ex.Message });
            }
        }

        // =============================================
        // PUT: api/Medicamento/5  (EDITAR + ALERTAS)
        // =============================================
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMedicamento(int id, [FromBody] MedicamentoCreaDTO dto)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var med = await _context.Medicamentos.FindAsync(id);
            if (med == null)
                return NotFound(new { message = "Medicamento no encontrado." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var errorMsg = await ValidarMedicamentoDto(dto, id);
            if (errorMsg != null)
                return BadRequest(new { message = errorMsg });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                med.Nombre_Comercial = dto.Nombre_Comercial.Trim();
                med.Nombre_Generico = dto.Nombre_Generico?.Trim();
                med.Codigo_Barras = dto.Codigo_Barras.Trim();
                med.Descripcion = dto.Descripcion?.Trim();
                med.Stock_Actual = dto.Stock_Actual;
                med.Stock_Minimo = dto.Stock_Minimo;
                med.Fecha_Vencimiento = dto.Fecha_Vencimiento;
                med.Precio_Lista = dto.Precio_Lista;
                med.Requiere_Receta = dto.Requiere_Receta;
                med.Laboratorio_Id = dto.Laboratorio_Id;
                med.Categoria_Id = dto.Categoria_Id;
                med.Presentacion_Id = dto.Presentacion_Id;

                // 🔔 Recalcular alertas según nuevos datos (stock, vencimiento, etc.)
                await AlertasService.EvaluarAlertasDeMedicamentoAsync(_context, med);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Medicamento actualizado." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { error = ex.Message });
            }
        }

        // =============================================
        // DELETE: api/Medicamento/5
        // (aquí solo borro; si quieres, luego podemos
        //  hacer soft delete o manejar alertas asociadas)
        // =============================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMedicamento(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id inválido." });

            var med = await _context.Medicamentos.FindAsync(id);
            if (med == null)
                return NotFound(new { message = "Medicamento no encontrado." });

            // Podrías validar si tiene ventas/compras antes de permitir eliminarlo

            _context.Medicamentos.Remove(med);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Medicamento eliminado." });
        }

        // ------------------------------------------------
        // VALIDACIONES de Medicamento (lógica reutilizable)
        // ------------------------------------------------
        private async Task<string?> ValidarMedicamentoDto(MedicamentoCreaDTO dto, int? idEditar)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre_Comercial))
                return "El nombre comercial es obligatorio.";

            if (dto.Fecha_Vencimiento <= DateTime.Today)
                return "La fecha de vencimiento debe ser mayor a la fecha actual.";

            if (dto.Precio_Lista <= 0)
                return "El precio de lista debe ser mayor a 0.";

            if (dto.Stock_Actual < 0 || dto.Stock_Minimo < 0)
                return "El stock no puede ser negativo.";

            // Código de barras solo dígitos, longitud razonable
            var regexCb = new Regex(@"^[0-9]{8,20}$");
            if (!regexCb.IsMatch(dto.Codigo_Barras.Trim()))
                return "El código de barras debe contener solo números (entre 8 y 20 dígitos).";

            // Validar FKs
            if (!await _context.Laboratorios.AnyAsync(l => l.Id == dto.Laboratorio_Id))
                return "El laboratorio especificado no existe.";

            if (!await _context.Categorias.AnyAsync(c => c.Id == dto.Categoria_Id))
                return "La categoría especificada no existe.";

            if (!await _context.Presentaciones.AnyAsync(p => p.Id == dto.Presentacion_Id))
                return "La presentación especificada no existe.";

            // Unicidad de Código de Barras
            var existeCodigo = await _context.Medicamentos
                .AnyAsync(m => m.Codigo_Barras == dto.Codigo_Barras.Trim() &&
                               (!idEditar.HasValue || m.Id != idEditar.Value));

            if (existeCodigo)
                return "Ya existe un medicamento con ese código de barras.";

            return null;
        }
    }
}
