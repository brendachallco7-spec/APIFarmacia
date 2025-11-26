using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class VentaCreaDTO
    {
        [Required]
        public int UsuarioId { get; set; } // Vendedor

        public int? ClienteId { get; set; } // Puede ser nulo

        [Required]
        public int MetodoPagoId { get; set; }

        [Required]
        public List<DetalleVentaCreaDTO> Detalles { get; set; } = new List<DetalleVentaCreaDTO>();
    }

    public class DetalleVentaCreaDTO
    {
        [Required]
        public int MedicamentoId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}