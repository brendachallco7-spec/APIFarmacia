using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class PersonaDTO
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }

        public bool Activo { get; set; }
    }
}