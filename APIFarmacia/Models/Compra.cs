using System;
using System.Collections.Generic;

namespace APIFarmacia.Models
{
    public class Compra
    {
        public int Id { get; set; }
        public DateTime Fecha_Compra { get; set; }
        public string Numero_Factura { get; set; }
        public int Proveedor_Id { get; set; }
        public int Usuario_Id { get; set; }
        public decimal Total_Compra { get; set; }

        public Proveedor Proveedor { get; set; }
        public Persona Usuario { get; set; }

        public ICollection<Detalle_Compra> Detalles { get; set; } = new List<Detalle_Compra>();
    }
}
