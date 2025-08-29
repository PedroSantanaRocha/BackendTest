using BackendTest.Model;
using Microsoft.EntityFrameworkCore;

namespace BackendTest.Infrastructure
{
    public class ConnectionContext : DbContext
    {
        public DbSet<Bike> Bikes { get; set; }
        public DbSet<Entregador> Entregadores { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=bike_rental;Username=postgres;Password=10042005");
        }
    }
}
