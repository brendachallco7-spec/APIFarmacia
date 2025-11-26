using System;

namespace APIFarmacia.Models
{
    public class Alerta
    {
        public int Id { get; set; }
        public int Tipo_Alerta_Id { get; set; }
        public int Medicamento_Id { get; set; }
        public DateTime Fecha_Generacion { get; set; }
        public bool Resuelto { get; set; }

        public Tipo_Alerta TipoAlerta { get; set; }
        public Medicamento Medicamento { get; set; }
    }
}
