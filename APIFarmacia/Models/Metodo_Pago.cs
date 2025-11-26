using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization; // Necesario para [JsonIgnore]

namespace APIFarmacia.Models
{
    [Table("Metodo_Pago")]
    public class Metodo_Pago
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // --- ESTO ERA LO QUE FALTABA ---
        // Relación inversa para que Entity Framework sepa que aqui van las ventas
        [JsonIgnore] // Importante: Evita bucles infinitos al convertir a JSON
        public ICollection<Venta> Ventas { get; set; }
    }
}