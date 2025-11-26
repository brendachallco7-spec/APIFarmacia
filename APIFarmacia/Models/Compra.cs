using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Compra")]
    public class Compra
    {
        public int Id { get; set; }

        public DateTime Fecha_Compra { get; set; }

        // El error decía que faltaba esto. Aquí está:
        public string Numero_Factura { get; set; }

        public int Proveedor_Id { get; set; }
        [ForeignKey("Proveedor_Id")]
        public Proveedor Proveedor { get; set; }

        public int Usuario_Id { get; set; }
        [ForeignKey("Usuario_Id")]
        public Persona Usuario { get; set; }

        public decimal Total_Compra { get; set; }

        // Relación con los detalles
        public ICollection<Detalle_Compra> Detalles { get; set; }
    }
}