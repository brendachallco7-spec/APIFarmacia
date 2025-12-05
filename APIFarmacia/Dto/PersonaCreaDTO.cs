using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class PersonaCreaDTO
    {
        [Required]
        [StringLength(100)]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$",
            ErrorMessage = "Los nombres solo pueden contener letras y espacios.")]
        public string Nombres { get; set; }

        [Required]
        [StringLength(100)]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$",
            ErrorMessage = "Los apellidos solo pueden contener letras y espacios.")]
        public string Apellidos { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^[0-9]+$",
            ErrorMessage = "El CI solo puede contener dígitos.")]
        public string Ci { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(100)]
        public string Correo { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Rol_Id debe ser mayor a cero.")]
        public int Rol_Id { get; set; }

        public bool Activo { get; set; } = true;
    }
}