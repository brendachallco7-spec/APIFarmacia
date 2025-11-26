using System.ComponentModel.DataAnnotations;

namespace APIFarmacia.Dto
{
    public class MetodoPagoCreaDTO
    {
        [Required]
        public string Nombre { get; set; }
    }
}