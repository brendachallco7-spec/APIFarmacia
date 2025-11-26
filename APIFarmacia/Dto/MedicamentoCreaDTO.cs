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
        public string Codigo_Barras { get; set; }

        [StringLength(255)]
        public string Descripcion { get; set; }

        // Si quieres permitir establecer stock desde la creación:
        public int Stock_Actual { get; set; } = 0;
        public int Stock_Minimo { get; set; } = 5;

        [Required]
        public DateTime Fecha_Vencimiento { get; set; }

        [Required]
        public decimal Precio_Lista { get; set; }

        public bool Requiere_Receta { get; set; } = false;

        [Required]
        public int Laboratorio_Id { get; set; }

        [Required]
        public int Categoria_Id { get; set; }

        [Required]
        public int Presentacion_Id { get; set; }
    }
}
