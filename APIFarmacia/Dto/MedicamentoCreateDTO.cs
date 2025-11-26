using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class MedicamentoCreateDTO
    {
        [Required]
        [StringLength(100)]
        public string NombreComercial { get; set; }

        [StringLength(100)]
        public string NombreGenerico { get; set; }

        [Required]
        [StringLength(50)]
        public string CodigoBarras { get; set; }

        public string Descripcion { get; set; }

        [Required]
        public DateTime FechaVencimiento { get; set; }

        [Required]
        public decimal PrecioLista { get; set; }

        [Required]
        public int Laboratorio_Id { get; set; }

        [Required]
        public int Categoria_Id { get; set; }

        [Required]
        public int Presentacion_Id { get; set; }
    }
}
