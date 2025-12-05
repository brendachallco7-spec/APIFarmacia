using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class ProveedorCreaDTO
    {
        [Required]
        [StringLength(150)]
        public string RazonSocial { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "El NIT solo puede contener dígitos.")]
        public string Nit { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "El teléfono solo puede contener dígitos.")]
        public string Telefono { get; set; }

        [EmailAddress(ErrorMessage = "El correo del proveedor no tiene un formato válido.")]
        [StringLength(100)]
        public string Correo { get; set; }
    }
}