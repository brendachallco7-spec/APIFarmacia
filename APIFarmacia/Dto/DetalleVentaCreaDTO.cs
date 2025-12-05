using System.ComponentModel.DataAnnotations;

namespace APIFarmacia.Dto
{
    public class DetalleVentaCreaDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "MedicamentoId debe ser mayor a cero.")]
        public int MedicamentoId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor o igual a 1.")]
        public int Cantidad { get; set; }
    }
}
