using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class CategoriaCreaDTO
    {
        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$",
            ErrorMessage = "El nombre solo puede contener letras y espacios.")]
        public string Nombre { get; set; }
    }

}