using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Detalle_Venta")]
    public class Detalle_Venta
    {
        public int Id { get; set; }

        public int Venta_Id { get; set; }
        [ForeignKey("Venta_Id")]
        [JsonIgnore] // Importante para que no traiga toda la venta de nuevo
        public Venta Venta { get; set; }

        public int Medicamento_Id { get; set; }
        [ForeignKey("Medicamento_Id")]
        public Medicamento Medicamento { get; set; }

        public int Cantidad { get; set; }
        public decimal Precio_Unitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}