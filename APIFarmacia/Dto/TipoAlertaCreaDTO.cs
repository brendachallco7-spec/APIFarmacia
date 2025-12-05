using System.ComponentModel.DataAnnotations;

namespace APIFarmacia.Dto
{
    public class TipoAlertaCreaDTO
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        // 1 = Alta, 2 = Media, 3 = Baja
        [Required]
        [Range(1, 3, ErrorMessage = "La prioridad debe estar entre 1 y 3.")]
        public int Prioridad { get; set; }
    }

}