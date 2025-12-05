using System;
using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class MedicamentoCreaDTO
    {
        [Required]
        [StringLength(100)]
        public string Nombre_Comercial { get; set; }

        [StringLength(100)]
        public string Nombre_Generico { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[0-9]{8,20}$",
            ErrorMessage = "El código de barras debe tener entre 8 y 20 dígitos numéricos.")]
        public string Codigo_Barras { get; set; }

        [StringLength(255)]
        public string Descripcion { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock actual no puede ser negativo.")]
        public int Stock_Actual { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
        public int Stock_Minimo { get; set; } = 5;

        [Required]
        public DateTime Fecha_Vencimiento { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio de lista debe ser mayor a 0.")]
        public decimal Precio_Lista { get; set; }

        public bool Requiere_Receta { get; set; } = false;

        [Required]
        [Range(1, int.MaxValue)]
        public int Laboratorio_Id { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Categoria_Id { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Presentacion_Id { get; set; }
    }
}
