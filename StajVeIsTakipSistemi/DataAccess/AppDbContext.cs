using Microsoft.EntityFrameworkCore;
using StajVeIsTakipSistemi.Entities;

namespace StajVeIsTakipSistemi.DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<Sirket> Sirketler { get; set; }
        public DbSet<Basvuru> Basvurular { get; set; }
        public DbSet<StajBasvurusu> StajBasvurulari { get; set; }
        public DbSet<IsBasvurusu> IsBasvurulari { get; set; }
        public DbSet<Mulakat> Mulakatlar { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=StajTakip.db");
        }
    }
}