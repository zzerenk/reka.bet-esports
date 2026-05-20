using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("users")] // Veritabanındaki tablo adı
    public class Kullanici
    {
        [Key]
        [Column("user_id")] // DB'deki kolon adı
        public int KullaniciId { get; set; }

        [Required]
        [Column("kullanici_adi")]
        [MaxLength(50)]
        public string KullaniciAdi { get; set; } = null!;

        [Required]
        [Column("email")]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [Column("sifre_hash")]
        [MaxLength(255)]
        public string SifreHash { get; set; } = null!;

        [Column("rol")]
        [MaxLength(20)]
        public string Rol { get; set; } = "user";

        [Column("uyelik_tipi")]
        [MaxLength(20)]
        public string UyelikTipi { get; set; } = "standart";

        [Column("cuzdan_bakiyesi", TypeName = "decimal(15,2)")]
        public decimal CuzdanBakiyesi { get; set; } = 0.00m;

        [Column("aktif_mi")]
        public bool AktifMi { get; set; } = true;

        [Column("olusturulma_tarihi")]
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}