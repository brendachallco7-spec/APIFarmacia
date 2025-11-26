using System.Collections.Generic;

namespace APIFarmacia.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // Relación 1..N con Persona
        public ICollection<Persona> Personas { get; set; }
    }
}
