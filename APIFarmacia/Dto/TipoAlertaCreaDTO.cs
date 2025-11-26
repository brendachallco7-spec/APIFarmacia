using System.ComponentModel.DataAnnotations;

namespace APIFarmacia.Dto
{
    public class TipoAlertaCreaDTO
    {
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Prioridad { get; set; }
    }
}