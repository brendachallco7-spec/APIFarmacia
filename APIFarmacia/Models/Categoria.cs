using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Categoria")]
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        [JsonIgnore]
        public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
    }
}
