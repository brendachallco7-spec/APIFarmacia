using System.ComponentModel.DataAnnotations;

namespace APIFarmacia.Dto
{
    public class DetalleCompraCreaDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "MedicamentoId debe ser mayor a cero.")]
        public int MedicamentoId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor o igual a 1.")]
        public int Cantidad { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El costo unitario debe ser mayor a 0.")]
        public decimal CostoUnitario { get; set; }
    }
}
