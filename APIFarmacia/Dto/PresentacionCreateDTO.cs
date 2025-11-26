using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class PresentacionCreateDTO
    {
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }
    }
}