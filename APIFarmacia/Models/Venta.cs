using System.Collections.Generic;

namespace APIFarmacia.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public int Usuario_Id { get; set; }
        public Persona Usuario { get; set; }

        public int? Cliente_Id { get; set; }  // Puede ser null
        public Persona Cliente { get; set; }

        public int Metodo_Pago_Id { get; set; }
        public Metodo_Pago Metodo_Pago { get; set; }

        public decimal Total_Venta { get; set; }

        public ICollection<Detalle_Venta> Detalles { get; set; } = new List<Detalle_Venta>();
    }
}
