using System.Collections.Generic;

namespace FarmaciaAPI.Models
{
    public class Laboratorio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Pais_Origen { get; set; }

        public ICollection<Medicamento> Medicamentos { get; set; }
    }
}
