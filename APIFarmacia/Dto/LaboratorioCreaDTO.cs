using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class LaboratorioCreaDTO
    {
        [Required]
        [StringLength(100)]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$",
            ErrorMessage = "El nombre del laboratorio solo puede contener letras y espacios.")]
        public string Nombre { get; set; }
    }
}