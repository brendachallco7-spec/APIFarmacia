using System.ComponentModel.DataAnnotations.Schema;

namespace APIFarmacia.Models
{
    [Table("Tipo_Alerta")]
    public class Tipo_Alerta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Prioridad { get; set; }
    }
}