namespace FarmaciaAPI.Models
{
    public class Detalle_Compra
    {
        public int Id { get; set; }
        public int Compra_Id { get; set; }
        public Compra Compra { get; set; }

        public int Medicamento_Id { get; set; }
        public Medicamento Medicamento { get; set; }

        public decimal Costo_Unitario { get; set; }
        public int Cantidad { get; set; }
    }


}
