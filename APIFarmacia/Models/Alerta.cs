using System.ComponentModel.DataAnnotations.Schema;

namespace APIFarmacia.Models
{
    [Table("Alerta")]
    public class Alerta
    {
        public int Id { get; set; }

        public int Tipo_Alerta_Id { get; set; }
        [ForeignKey("Tipo_Alerta_Id")]
        public Tipo_Alerta Tipo_Alerta { get; set; }

        public int Medicamento_Id { get; set; }
        [ForeignKey("Medicamento_Id")]
        public Medicamento Medicamento { get; set; }

        public DateTime Fecha_Generacion { get; set; }

        public bool Resuelto { get; set; } // En SQL es BIT, aquí bool
    }
}