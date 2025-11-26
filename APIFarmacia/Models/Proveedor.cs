using System.Collections.Generic;

namespace APIFarmacia.Models
{
    public class Proveedor
    {
        public int Id { get; set; }
        public string Razon_Social { get; set; }
        public string Nit { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        public ICollection<Compra> Compras { get; set; }
    }
}
