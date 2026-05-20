using Microsoft.EntityFrameworkCore;
using reka.bet_web.Models.Entities; // Modellerin bu klasörde olacağını varsayıyoruz

namespace reka.bet_web.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // 1. KULLANICILAR VE CÜZDAN
        public DbSet<User> Users { get; set; }
        public DbSet<CuzdanHareketi> CuzdanHareketleri { get; set; }

        // 2. OYUN, LİG, SERİ VE ORGANİZATÖRLER
        public DbSet<Oyun> Oyunlar { get; set; }
        public DbSet<Lig> Ligler { get; set; }
        public DbSet<Seri> Seriler { get; set; }
        public DbSet<Organizator> Organizatorler { get; set; }

        // 3. TURNUVA VE TAKIMLAR
        public DbSet<Turnuva> Turnuvalar { get; set; }
        public DbSet<Takim> Takimlar { get; set; }
        public DbSet<TurnuvaTakimi> TurnuvaTakimlari { get; set; }

        // 4. OYUNCULAR
        public DbSet<Oyuncu> Oyuncular { get; set; }
        public DbSet<OyuncuTransferGecmisi> OyuncuTransferGecmisi { get; set; }
        public DbSet<OyuncuIstatistik> OyuncuIstatistikleri { get; set; }

        // 5. MAÇLAR VE PUAN DURUMU
        public DbSet<Mac> Maclar { get; set; }
        public DbSet<PuanDurumu> PuanDurumlari { get; set; }
        public DbSet<MacOyuncuSkoru> MacOyuncuSkorlari { get; set; }

        // 6. BAHİS VE KUPONLAR
        public DbSet<BahisTuru> BahisTurleri { get; set; }
        public DbSet<MacBahisi> MacBahisleri { get; set; }
        public DbSet<Kupon> Kuponlar { get; set; }
        public DbSet<KuponDetayi> KuponDetaylari { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================
            // A. BİRLEŞİK ANAHTARLAR (COMPOSITE KEYS)
            // =========================================================

            // Turnuva Takımları tablosunda turnuva_id ve takim_id birleşimi Primary Key'dir
            modelBuilder.Entity<TurnuvaTakimi>()
                .HasKey(tt => new { tt.TurnuvaId, tt.TakimId });

            // Puan Durumu tablosundaki UNIQUE kısıtlaması (turnuva_id, takim_id, grup_adi)
            modelBuilder.Entity<PuanDurumu>()
                .HasIndex(p => new { p.TurnuvaId, p.TakimId, p.GrupAdi })
                .IsUnique();

            // Oyuncu İstatistikleri tablosundaki UNIQUE kısıtlaması (turnuva_id, oyuncu_id)
            modelBuilder.Entity<OyuncuIstatistik>()
                .HasIndex(o => new { o.TurnuvaId, o.OyuncuId })
                .IsUnique();


            // =========================================================
            // B. ÇOKLU İLİŞKİLER VE SİLME KISITLAMALARI (RESTRICT)
            // SQL Server'da aynı tabloya birden fazla Cascade Delete olamaz.
            // =========================================================

            // Maçlar -> Takımlar İlişkisi (Takım1, Takım2 ve Kazanan)
            modelBuilder.Entity<Mac>()
                .HasOne(m => m.Takim1)
                .WithMany()
                .HasForeignKey(m => m.Takim1Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mac>()
                .HasOne(m => m.Takim2)
                .WithMany()
                .HasForeignKey(m => m.Takim2Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mac>()
                .HasOne(m => m.KazananTakim)
                .WithMany()
                .HasForeignKey(m => m.KazananTakimId)
                .OnDelete(DeleteBehavior.Restrict);

            // Oyuncu Transfer Geçmişi -> Takımlar İlişkisi (Eski Takım, Yeni Takım)
            modelBuilder.Entity<OyuncuTransferGecmisi>()
                .HasOne(t => t.EskiTakim)
                .WithMany()
                .HasForeignKey(t => t.EskiTakimId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OyuncuTransferGecmisi>()
                .HasOne(t => t.YeniTakim)
                .WithMany()
                .HasForeignKey(t => t.YeniTakimId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}