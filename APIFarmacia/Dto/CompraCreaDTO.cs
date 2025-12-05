using APIFarmacia.Dto;
using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class CompraCreaDTO
    {
        [Required]
        [StringLength(50)]
        public string NumeroFactura { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "ProveedorId debe ser mayor a cero.")]
        public int ProveedorId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "UsuarioId debe ser mayor a cero.")]
        public int UsuarioId { get; set; } // Empleado que registra la compra

        [Required]
        [MinLength(1, ErrorMessage = "Debe haber al menos un detalle.")]
        public List<DetalleCompraCreaDTO> Detalles { get; set; } = new List<DetalleCompraCreaDTO>();
    }
}