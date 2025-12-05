using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Proveedor")]
    public class Proveedor
    {
        public int Id { get; set; }
        public string Razon_Social { get; set; }
        public string Nit { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        [JsonIgnore]
        public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    }
}
