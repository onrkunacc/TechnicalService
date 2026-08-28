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
        public DbSet<IsTakvimGorev> IsTakvimGorevleri { get; set; } = null!;
        public DbSet<YardimciBirimServis> YardimciBirimServisler { get; set; } = default!;
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<TaskMention> TaskMentions => Set<TaskMention>();
        public DbSet<NobetTakvimi> NobetTakvimleri { get; set; }
        public DbSet<CihazHareket> CihazHareketleri { get; set; }
        public DbSet<CihazBelge> CihazBelgeleri { get; set; }

        public DbSet<YardimciBirimHareket> YardimciBirimHareketleri { get; set; }
        public DbSet<CihazTanimi> CihazTanimlari { get; set; }
        public DbSet<ModulTipi> ModulTipleri { get; set; }

        public DbSet<GenelBelge> GenelBelgeler { get; set; }
        public DbSet<GenelBelgeOkuma> GenelBelgeOkumalari { get; set; }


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

            
            modelBuilder.Entity<IsTakvimGorev>()
                .HasOne(x => x.OlusturanKullanici)
                .WithMany()
                .HasForeignKey(x => x.OlusturanKullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<YardimciBirimServis>(e =>
            {
                e.HasKey(x => x.Id);

                // Kurum (Hastane)
                e.HasOne(x => x.Kurum)
                    .WithMany()
                    .HasForeignKey(x => x.KurumId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Yardımcı Birim
                e.HasOne(x => x.YardimciBirim)
                    .WithMany()
                    .HasForeignKey(x => x.YardimciBirimId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Opsiyonel FK'ler (hepsi NoAction: zincir cascade oluşmasın)
                e.HasOne(x => x.CagriNedeni)
                    .WithMany()
                    .HasForeignKey(x => x.CagriNedeniId)
                    .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.Durum)
                    .WithMany()
                    .HasForeignKey(x => x.DurumId)
                    .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.Personel)
                    .WithMany()
                    .HasForeignKey(x => x.PersonelId)
                    .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.KaydiYapan)
                    .WithMany()
                    .HasForeignKey(x => x.KaydiYapanId)
                    .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.Kapatan)
                    .WithMany()
                    .HasForeignKey(x => x.KapatanId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<TaskMention>()
                .HasIndex(x => new { x.TaskId, x.MentionedUserId })
                .IsUnique();

            modelBuilder.Entity<Notification>()
                .HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAt });

            modelBuilder.Entity<TaskMention>()
                .HasOne(x => x.Task)
                .WithMany(x => x.Mentions)
                .HasForeignKey(x => x.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskMention>()
                .HasOne(x => x.MentionedUser)
                .WithMany()
                .HasForeignKey(x => x.MentionedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskMention>()
                .HasOne(x => x.MentionedByUser)
                .WithMany()
                .HasForeignKey(x => x.MentionedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NobetTakvimi>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Tarih).HasColumnType("date");
                e.Property(x => x.Not).HasMaxLength(500);
                e.HasOne(x => x.Kullanici)
                 .WithMany()
                 .HasForeignKey(x => x.KullaniciId)
                 .OnDelete(DeleteBehavior.Cascade);
                // Aynı kişi aynı günde sadece bir kez nöbetçi olabilir
                e.HasIndex(x => new { x.KullaniciId, x.Tarih }).IsUnique();
            });

            modelBuilder.Entity<CihazHareket>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Tip).HasConversion<int>();
                e.Property(x => x.BakimAciklama).HasMaxLength(500);
                e.Property(x => x.Not).HasMaxLength(1000);

                // Cihaz silinince hareket kayıtları da silinsin (tek yol, sorunsuz)
                e.HasOne(x => x.Cihaz)
                 .WithMany()
                 .HasForeignKey(x => x.CihazId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.EskiHastane)
                 .WithMany()
                 .HasForeignKey(x => x.EskiHastaneId)
                 .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.YeniHastane)
                 .WithMany()
                 .HasForeignKey(x => x.YeniHastaneId)
                 .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.KaydedenKullanici)
                 .WithMany()
                 .HasForeignKey(x => x.KaydedenKullaniciId)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<CagriNedeni>().ToTable("CagriNedenleri", "teknikoz");
            modelBuilder.Entity<CihazHareket>().ToTable("CihazHareketleri", "teknikoz");
            modelBuilder.Entity<Durum>().ToTable("Durumlar", "teknikoz");
            modelBuilder.Entity<IsTakvimGorev>().ToTable("IsTakvimGorevleri", "teknikoz");
            modelBuilder.Entity<MudahaleTipi>().ToTable("MudahaleTipleri", "teknikoz");
            modelBuilder.Entity<Notification>().ToTable("Notifications", "teknikoz");
            modelBuilder.Entity<NobetTakvimi>().ToTable("NobetTakvimleri", "teknikoz");
            modelBuilder.Entity<ParcaHareket>().ToTable("ParcaHareketleri", "teknikoz");
            modelBuilder.Entity<ProblemAciklama>().ToTable("ProblemAciklamalari", "teknikoz");
            modelBuilder.Entity<Servis>().ToTable("Servisler", "teknikoz");
            modelBuilder.Entity<ServisMudahale>().ToTable("ServisMudahaleleri", "teknikoz");
            modelBuilder.Entity<TaskMention>().ToTable("TaskMentions", "teknikoz");
            modelBuilder.Entity<YardimciBirim>().ToTable("YardimciBirimler", "teknikoz");
            modelBuilder.Entity<YardimciBirimServis>().ToTable("YardimciBirimServisler", "teknikoz");
            modelBuilder.Entity<YedekParca>().ToTable("YedekParcalar", "teknikoz");
         

            modelBuilder.Entity<CihazBelge>(e =>
            {
                e.HasKey(x => x.CihazBelgeId);

                e.HasOne(x => x.Cihaz)
                 .WithMany()
                 .HasForeignKey(x => x.CihazId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.YukleyenKullanici)
                 .WithMany()
                 .HasForeignKey(x => x.YukleyenKullaniciId)
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasQueryFilter(x => !x.IsDeleted);  // soft delete global filter
            });

            modelBuilder.Entity<YardimciBirimHareket>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Tip).HasConversion<int>();
                e.Property(x => x.BakimAciklama).HasMaxLength(500);
                e.Property(x => x.Not).HasMaxLength(1000);

                e.HasOne(x => x.YardimciBirim)
                 .WithMany()
                 .HasForeignKey(x => x.YardimciBirimId)
                 .OnDelete(DeleteBehavior.Cascade);

                // SQL Server cascade path hatası önlemek için NoAction
                e.HasOne(x => x.EskiHastane)
                 .WithMany()
                 .HasForeignKey(x => x.EskiHastaneId)
                 .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.YeniHastane)
                 .WithMany()
                 .HasForeignKey(x => x.YeniHastaneId)
                 .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(x => x.KaydedenKullanici)
                 .WithMany()
                 .HasForeignKey(x => x.KaydedenKullaniciId)
                 .OnDelete(DeleteBehavior.NoAction);

                // teknikoz schema (diğer tablolarla tutarlı)
                e.ToTable("YardimciBirimHareketleri", "teknikoz");
            });
        }


    }
}
