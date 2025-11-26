using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class LaboratorioDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string PaisOrigen { get; set; }
    }
}