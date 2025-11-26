using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class PersonaCreaDTO
    {
        [Required]
        [StringLength(100)]
        public string Nombres { get; set; }

        [Required]
        [StringLength(100)]
        public string Apellidos { get; set; }

        [Required]
        [StringLength(20)]
        public string Ci { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public int Rol_Id { get; set; }

        public bool Activo { get; set; } = true;
    }
}