using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization; // Necesario para [JsonIgnore]

namespace APIFarmacia.Models
{
    [Table("Metodo_Pago")]
    public class Metodo_Pago
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        [JsonIgnore]
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}