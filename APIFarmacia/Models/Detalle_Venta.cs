namespace FarmaciaAPI.Models
{
    public class Detalle_Venta
    {
        public int Id { get; set; }
        public int Venta_Id { get; set; }
        public Venta Venta { get; set; }

        public int Medicamento_Id { get; set; }
        public Medicamento Medicamento { get; set; }

        public decimal Precio_Unitario { get; set; }
        public decimal Subtotal { get; set; }
        public int Cantidad { get; set; }
    }

}
