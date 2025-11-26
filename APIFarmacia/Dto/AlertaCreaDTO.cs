using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto // Usamos tu namespace preferido
{
    public class AlertaCreaDTO
    {
        [Required]
        public int TipoAlertaId { get; set; }

        [Required]
        public int MedicamentoId { get; set; }

        // La fecha y el estado 'Resuelto' se ponen automáticos en el backend
    }
}