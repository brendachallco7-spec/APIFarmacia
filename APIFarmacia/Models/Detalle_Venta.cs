using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Detalle_Venta")]
    public class Detalle_Venta
    {
        public int Id { get; set; }

        public int Venta_Id { get; set; }

        [ForeignKey(nameof(Venta_Id))]
        [JsonIgnore]
        public Venta Venta { get; set; }

        public int Medicamento_Id { get; set; }

        [ForeignKey(nameof(Medicamento_Id))]
        public Medicamento Medicamento { get; set; }

        public int Cantidad { get; set; }
        public decimal Precio_Unitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}