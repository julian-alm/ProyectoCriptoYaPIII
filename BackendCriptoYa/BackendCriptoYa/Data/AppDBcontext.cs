using BackendCriptoYa.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendCriptoYa.Data
{
    public class AppDBcontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CriptoYa;Trusted_Connection=True;MultipleActiveResultSets=True");
        }

        public DbSet<Usuarios> usuarios { get; set; }
        public DbSet<Transacciones> transacciones { get; set; }
        public DbSet<CriptoMoneda> criptoMonedas { get; set; }
    }
}
