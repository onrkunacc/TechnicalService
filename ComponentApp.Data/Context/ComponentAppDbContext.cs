using ComponentApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Context
{
    public class ComponentAppDbContext : DbContext
    {
        private readonly IConfiguration _configuration;
        public ComponentAppDbContext(DbContextOptions<ComponentAppDbContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }
        public DbSet<Kullanicilar> Kullanicilar { get; set; }
        public DbSet<Rol> Roller { get; set; }
        public DbSet<Parca> Parcalar { get; set; }
        public DbSet<Cihaz> Cihazlar { get; set; }
        public DbSet<Hastane> Hastaneler { get; set; }
        public DbSet<Aksiyon> Aksiyonlar { get; set; }
        public DbSet<Istek> Istekler { get; set; }
        public DbSet<Stok_Parcalar> Stok_Parcalar { get; set; }
        public DbSet<Kullanici_Stok> Kullanici_Stok { get; set; }
        public DbSet<GecmisIstek> GecmisIstekler { get; set; }
        public DbSet<CertificateCounter> CertificateCounter { get; set; }
        public DbSet<FseKullanici> FseKullanicilar { get; set; }

        public DbSet<Servis> Servisler { get; set; }
        public DbSet<ServisMudahale> ServisMudahaleleri { get; set; }
        public DbSet<MudahaleTipi> MudahaleTipleri { get; set; }
        public DbSet<ProblemAciklama> ProblemAciklamalari { get; set; }
        public DbSet<CagriNedeni> CagriNedenleri { get; set; }
        public DbSet<Durum> Durumlar { get; set; }
        public DbSet<ParcaHareket> ParcaHareketleri { get; set; }
        public DbSet<YedekParca> YedekParcalar { get; set; }
        public DbSet<YardimciBirim> YardimciBirimler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Istek>()
                .HasOne(i => i.Parca)
                .WithMany()
                .HasForeignKey(i => i.ParcaId)
                .OnDelete(DeleteBehavior.Cascade);  // Parça silinirse, ona bağlı istekler de silinsin.

            modelBuilder.Entity<Istek>()
                .HasOne(i => i.IsteyenKullanici)
                .WithMany()
                .HasForeignKey(i => i.IsteyenKullaniciId)
                .OnDelete(DeleteBehavior.Restrict);  // Kullanıcı silindiğinde, ilgili istekler silinmemeli.

            modelBuilder.Entity<Istek>()
                .HasOne(i => i.Hastane)
                .WithMany()
                .HasForeignKey(i => i.HastaneId)
                .OnDelete(DeleteBehavior.Restrict);  // Hastane silindiğinde, istekler etkilenmemeli.

            modelBuilder.Entity<Istek>()
                .HasOne(i => i.Aksiyon)
                .WithMany(a => a.Istekler)
                .HasForeignKey(i => i.AksiyonId)
                .OnDelete(DeleteBehavior.Restrict);  // Aksiyon silinirse istekler silinmemeli.

            modelBuilder.Entity<Istek>()
                .HasOne(i => i.GeldiKullanici)
                .WithMany()
                .HasForeignKey(i => i.GeldiKullaniciId)
                .OnDelete(DeleteBehavior.SetNull);  // Kullanıcı silindiğinde, ilgili istekler null yapılır ama silinmez.

            modelBuilder.Entity<Istek>()
                .Property(i => i.Cost)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Kullanicilar>()
                  .HasKey(k => k.KullaniciId);

            modelBuilder.Entity<Kullanicilar>()
                  .Property(k => k.Bakiye)
                  .HasPrecision(18, 2);



            modelBuilder.Entity<Cihaz>()
                .HasOne(c => c.Hastane)
                .WithMany(h => h.Cihazlar)
                .HasForeignKey(c => c.HastaneId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<GecmisIstek>(entity =>
            {
                entity.HasKey(e => e.GecmisIstekId);  // Primary key tanımlama

                // İsteğe bağlı olarak kolon özellikleri tanımlayabilirsiniz
                entity.Property(e => e.ParcaNo)
                      .HasMaxLength(255)
                      .IsRequired();  // ParcaNo'nun zorunlu olduğunu belirtiyoruz

                entity.Property(e => e.TarihSaat)
                      .HasDefaultValueSql("GETDATE()");  // Varsayılan olarak geçerli tarihi atama
            });

            modelBuilder.Entity<CertificateCounter>().HasData(new CertificateCounter
            {
                Id = 1,
                LastNumber = 1206
            });

            base.OnModelCreating(modelBuilder);
        }


    }
}
