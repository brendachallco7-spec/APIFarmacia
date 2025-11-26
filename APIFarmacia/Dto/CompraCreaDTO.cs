using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class CompraCreaDTO
    {
        [Required]
        public string NumeroFactura { get; set; }

        [Required]
        public int ProveedorId { get; set; }

        [Required]
        public int UsuarioId { get; set; } // El empleado que recibe la carga

        [Required]
        public List<DetalleCompraCreaDTO> Detalles { get; set; } = new List<DetalleCompraCreaDTO>();
    }

    public class DetalleCompraCreaDTO
    {
        [Required]
        public int MedicamentoId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal CostoUnitario { get; set; } // Costo al que lo compramos
    }
}