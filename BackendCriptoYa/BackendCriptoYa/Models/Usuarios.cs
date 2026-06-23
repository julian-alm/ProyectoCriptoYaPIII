namespace BackendCriptoYa.Models
{
    public class Usuarios
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Password { get; set; }
        public bool EsAdmin { get; set; }
    }
}
