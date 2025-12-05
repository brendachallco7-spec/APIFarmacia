using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Persona")]
    public class Persona
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Ci { get; set; }
        public string Correo { get; set; }

        // Se usará más adelante con hash (no exponer en JSON)
        [JsonIgnore]
        public string Password { get; set; }

        public int Rol_Id { get; set; }

        [ForeignKey(nameof(Rol_Id))]
        public Rol Rol { get; set; }

        public bool Activo { get; set; }

        [JsonIgnore]
        public ICollection<Compra> ComprasRegistradas { get; set; } = new List<Compra>();

        [JsonIgnore]
        public ICollection<Venta> VentasComoVendedor { get; set; } = new List<Venta>();

        [JsonIgnore]
        public ICollection<Venta> VentasComoCliente { get; set; } = new List<Venta>();
    }

}

