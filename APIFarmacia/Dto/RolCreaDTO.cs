using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class RolCreaDTO
    {
        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$",
            ErrorMessage = "El nombre del rol solo puede contener letras y espacios.")]
        public string Nombre { get; set; }
    }
}