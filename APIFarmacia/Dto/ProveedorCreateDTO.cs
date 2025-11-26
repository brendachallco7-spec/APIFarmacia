using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class ProveedorCreateDTO
    {
        [Required]
        [StringLength(150)]
        public string RazonSocial { get; set; }

        [Required]
        [StringLength(20)]
        public string Nit { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; }
    }
}