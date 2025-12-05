using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Venta")]
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha_Venta { get; set; }

        public int Usuario_Id { get; set; }

        // Vendedor
        [ForeignKey(nameof(Usuario_Id))]
        public Persona Usuario { get; set; }

        public int? Cliente_Id { get; set; }

        // Cliente opcional
        [ForeignKey(nameof(Cliente_Id))]
        public Persona Cliente { get; set; }

        public int Metodo_Pago_Id { get; set; }

        [ForeignKey(nameof(Metodo_Pago_Id))]
        public Metodo_Pago Metodo_Pago { get; set; }

        public decimal Total_Venta { get; set; }

        public ICollection<Detalle_Venta> Detalles { get; set; } = new List<Detalle_Venta>();
    }
}