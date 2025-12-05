using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Compra")]
    public class Compra
    {
        public int Id { get; set; }
        public DateTime Fecha_Compra { get; set; }
        public string Numero_Factura { get; set; }

        public int Proveedor_Id { get; set; }

        [ForeignKey(nameof(Proveedor_Id))]
        public Proveedor Proveedor { get; set; }

        public int Usuario_Id { get; set; }

        // Usuario = Persona que registra la compra
        [ForeignKey(nameof(Usuario_Id))]
        public Persona Usuario { get; set; }

        public decimal Total_Compra { get; set; }

        public ICollection<Detalle_Compra> Detalles { get; set; } = new List<Detalle_Compra>();
    }
}