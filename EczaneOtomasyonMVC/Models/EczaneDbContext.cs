using Microsoft.EntityFrameworkCore;

namespace EczaneOtomasyonMVC.Models
{
    public class EczaneDbContext : DbContext
    {
        public EczaneDbContext(DbContextOptions<EczaneDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ilac> Ilaclar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Tedarikci> Tedarikciler { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Satis> Satislar { get; set; }

    }


}
