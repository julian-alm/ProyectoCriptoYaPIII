namespace BackendCriptoYa.Models
{
    public class Transacciones
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int CriptoMonedaId { get; set; }
        public string Accion { get; set; }
        public double Cantidad { get; set; }
        public double Dinero { get; set; }
        public DateTime Fecha { get; set; }

        public Usuarios? usuarios { get; set; }
        public CriptoMoneda? criptoMoneda { get; set; }
    }
}
