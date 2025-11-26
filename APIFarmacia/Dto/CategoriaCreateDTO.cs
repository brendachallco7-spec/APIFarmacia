using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class CategoriaCreateDTO
    {
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }
    }
}