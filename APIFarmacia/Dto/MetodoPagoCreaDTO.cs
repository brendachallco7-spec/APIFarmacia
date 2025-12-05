using System.ComponentModel.DataAnnotations;

namespace APIFarmacia.Dto
{
    public class MetodoPagoCreaDTO
    {
        [Required]
        [StringLength(100)]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]+$",
            ErrorMessage = "El nombre del método de pago solo puede contener letras y espacios.")]
        public string Nombre { get; set; }
    }
}