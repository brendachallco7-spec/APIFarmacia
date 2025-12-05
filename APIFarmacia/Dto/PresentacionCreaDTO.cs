using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class PresentacionCreaDTO
    {
        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$",
            ErrorMessage = "El nombre de la presentación solo puede contener letras y espacios.")]
        public string Nombre { get; set; }
    }
}