using Microsoft.EntityFrameworkCore;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Data
{
    public class LokantaDbContext : DbContext
    {
        public DbSet<Masa> Masalar { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisDetay> SiparisDetaylari { get; set; }
        public DbSet<Gider> Giderler { get; set; }
        
        public DbSet<Gelir> Gelirler { get; set; }
        public DbSet<KasaHareket> KasaHareketleri { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Personel> Personeller { get; set; }







        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SiparisDetay>()
                .HasOne(d => d.Siparis)
                .WithMany(s => s.SiparisDetaylari)
                .HasForeignKey(d => d.SiparisID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SiparisDetay>()
                .HasOne(d => d.Masa)
                .WithMany()
                .HasForeignKey(d => d.MasaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SiparisDetay>()
                .HasOne(d => d.Urun)
                .WithMany(u => u.SiparisDetaylari)
                .HasForeignKey(d => d.UrunID)
                .OnDelete(DeleteBehavior.Restrict);
        }





        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=LokantaDB;Trusted_Connection=True;TrustServerCertificate=True;");


        }

    }
}
