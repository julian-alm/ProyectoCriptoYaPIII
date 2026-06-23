namespace BackendCriptoYa.Models.DTOs
{
    public class CriptoMoneda_dto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public double PrecioCompra { get; set; }
        public double PrecioVenta { get; set; }
    }
}
