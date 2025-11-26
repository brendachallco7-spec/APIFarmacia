using System.Collections.Generic;

namespace FarmaciaAPI.Models
{
    public class Tipo_Alerta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Prioridad { get; set; }

        public ICollection<Alerta> Alertas { get; set; }
    }
}
