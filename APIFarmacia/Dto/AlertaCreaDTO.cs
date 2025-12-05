using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto // Usamos tu namespace preferido
{
    public class AlertaCreaDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "TipoAlertaId debe ser mayor a cero.")]
        public int TipoAlertaId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "MedicamentoId debe ser mayor a cero.")]
        public int MedicamentoId { get; set; }
    }
}