using System.Collections.Generic;

namespace APIFarmacia.Models
{
    public class Metodo_Pago
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public ICollection<Venta> Ventas { get; set; }
    }
}
