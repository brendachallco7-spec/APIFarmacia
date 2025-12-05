using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization; // Necesario

namespace APIFarmacia.Models
{
    [Table("Detalle_Compra")]
    public class Detalle_Compra
    {
        public int Id { get; set; }

        public int Compra_Id { get; set; }

        [ForeignKey(nameof(Compra_Id))]
        [JsonIgnore]
        public Compra Compra { get; set; }

        public int Medicamento_Id { get; set; }

        [ForeignKey(nameof(Medicamento_Id))]
        public Medicamento Medicamento { get; set; }

        public int Cantidad { get; set; }
        public decimal Costo_Unitario { get; set; }
    }
}