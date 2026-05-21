using Microsoft.EntityFrameworkCore;

namespace KargoTakipSistemi.Models
{
    // DbContext sınıfından miras alıyoruz ki Entity Framework'ün özelliklerini kullansın
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }

        // Veritabanında oluşacak tablolarımız
        public DbSet<Sube> Subeler { get; set; }
        public DbSet<Kargo> Kargolar { get; set; }
        public DbSet<DurumKayiti> DurumKayitlari { get; set; }
    }
}