using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Dto
{
    public class MedicamentoDTO
    {
        public int Id { get; set; }
        public string NombreComercial { get; set; }
        public string NombreGenerico { get; set; }
        public string CodigoBarras { get; set; }
        public int StockActual { get; set; }
        public decimal PrecioLista { get; set; }

        public string Laboratorio { get; set; }
        public string Categoria { get; set; }
        public string Presentacion { get; set; }
    }
}
namespace APIFarmacia.Dto
{
    public class MedicamentoDTO
    {
    }
}
