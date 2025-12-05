using APIFarmacia.Dto;
using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class VentaCreaDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "UsuarioId debe ser mayor a cero.")]
        public int UsuarioId { get; set; } // Vendedor (Persona.Id)

        [Range(1, int.MaxValue, ErrorMessage = "ClienteId debe ser mayor a cero.")]
        public int? ClienteId { get; set; } // Puede ser nulo

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "MetodoPagoId debe ser mayor a cero.")]
        public int MetodoPagoId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "La venta debe tener al menos un detalle.")]
        public List<DetalleVentaCreaDTO> Detalles { get; set; } = new List<DetalleVentaCreaDTO>();
    }
}