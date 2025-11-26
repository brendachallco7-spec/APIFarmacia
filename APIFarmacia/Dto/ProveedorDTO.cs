using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class ProveedorDTO
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; }
        public string Nit { get; set; }
    }
}