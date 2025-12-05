using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Tipo_Alerta")]
    public class Tipo_Alerta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        // 1 = Alta, 2 = Media, 3 = Baja
        public int Prioridad { get; set; }

        [JsonIgnore]
        public ICollection<Alerta> Alertas { get; set; } = new List<Alerta>();
    }
}