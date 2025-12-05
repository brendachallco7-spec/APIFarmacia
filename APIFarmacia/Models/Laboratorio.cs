using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Laboratorio")]
    public class Laboratorio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        [JsonIgnore]
        public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
    }
}
