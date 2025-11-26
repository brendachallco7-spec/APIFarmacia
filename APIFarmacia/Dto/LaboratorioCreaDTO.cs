using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class LaboratorioCreaDTO
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(50)]
        public string PaisOrigen { get; set; }
    }
}