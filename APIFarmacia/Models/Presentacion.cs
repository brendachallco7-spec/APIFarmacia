using System.Collections.Generic;

namespace APIFarmacia.Models
{
    public class Presentacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public ICollection<Medicamento> Medicamentos { get; set; }
    }
}
