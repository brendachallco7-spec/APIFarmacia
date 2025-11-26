using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    public class Medicamento
    {
        public int Id { get; set; }
        public string Nombre_Comercial { get; set; }
        public string Nombre_Generico { get; set; }
        public string Codigo_Barras { get; set; }
        public string Descripcion { get; set; }
        public int Stock_Actual { get; set; }
        public int Stock_Minimo { get; set; }
        public DateTime Fecha_Vencimiento { get; set; }
        public decimal Precio_Lista { get; set; }
        public bool Requiere_Receta { get; set; }

        public int Laboratorio_Id { get; set; }
        public int Categoria_Id { get; set; }
        public int Presentacion_Id { get; set; }

        public Laboratorio Laboratorio { get; set; }
        public Categoria Categoria { get; set; }
        public Presentacion Presentacion { get; set; }

        public ICollection<Detalle_Compra> Detalles_Compra { get; set; }
        public ICollection<Detalle_Venta> Detalles_Venta { get; set; }
        public ICollection<Alerta> Alertas { get; set; }

    }
}
