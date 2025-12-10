using Microsoft.EntityFrameworkCore;

namespace AfetYardımPlatformu.Models
{
    public class AfetDbContext : DbContext
    {
        public AfetDbContext(DbContextOptions<AfetDbContext> options) : base(options) { }
        public AfetDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=AfetDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Gonullu> Gonulluler { get; set; }
        public DbSet<Yardim> Yardimlar { get; set; }
    }
} 