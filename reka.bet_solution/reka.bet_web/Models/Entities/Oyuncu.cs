using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("oyuncular")]
    public class Oyuncu
    {
        [Key]
        [Column("oyuncu_id")]
        public int OyuncuId { get; set; }

        [Column("suanki_takim_id")]
        public int? SuankiTakimId { get; set; }

        [ForeignKey("SuankiTakimId")]
        public Takim? SuankiTakim { get; set; } // Ana nesneye (Takıma) referans

        [Column("suanki_oyun_id")]
        public int? SuankiOyunId { get; set; }

        [ForeignKey("SuankiOyunId")]
        public Oyun? SuankiOyun { get; set; }

        [Required]
        [Column("kullanici_adi")]
        [MaxLength(100)]
        public string KullaniciAdi { get; set; } = null!;

        [Column("ad")]
        [MaxLength(100)]
        public string? Ad { get; set; }

        [Column("soyad")]
        [MaxLength(100)]
        public string? Soyad { get; set; }

        [Column("rol")]
        [MaxLength(50)]
        public string? Rol { get; set; }

        // URL yerine doğrudan resmi tutacak alan (BLOB)
        [Column("resim")]
        public byte[]? Resim { get; set; }

        [Column("onay_durumu")]
        [MaxLength(20)]
        public string OnayDurumu { get; set; } = "Onaylandi";

        [Column("aktif_mi")]
        public bool AktifMi { get; set; } = true;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}