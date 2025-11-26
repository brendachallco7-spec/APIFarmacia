namespace FarmaciaAPI.Models
{
    public class Persona
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Ci { get; set; }
        public string Correo { get; set; }
        public string Password { get; set; }
        public int Rol_Id { get; set; }
        public bool Activo { get; set; }

        // Relación con Rol
        public Rol Rol { get; set; }

        public ICollection<Compra> ComprasRegistradas { get; set; } = new List<Compra>();
        public ICollection<Venta> VentasComoVendedor { get; set; } = new List<Venta>();
        public ICollection<Venta> VentasComoCliente { get; set; } = new List<Venta>();
    }
}
namespace APIFarmacia.Models
{
    public class Persona
    {
    }
}
