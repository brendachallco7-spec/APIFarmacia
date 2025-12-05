using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace APIFarmacia.Models
{
    [Table("Medicamento")]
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

        [ForeignKey(nameof(Laboratorio_Id))]
        public Laboratorio Laboratorio { get; set; }

        [ForeignKey(nameof(Categoria_Id))]
        public Categoria Categoria { get; set; }

        [ForeignKey(nameof(Presentacion_Id))]
        public Presentacion Presentacion { get; set; }

        [JsonIgnore]
        public ICollection<Detalle_Compra> Detalles_Compra { get; set; } = new List<Detalle_Compra>();

        [JsonIgnore]
        public ICollection<Detalle_Venta> Detalles_Venta { get; set; } = new List<Detalle_Venta>();

        [JsonIgnore]
        public ICollection<Alerta> Alertas { get; set; } = new List<Alerta>();
    }

}
