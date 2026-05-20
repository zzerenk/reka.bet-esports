using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("kuponlar")]
    public class Kupon
    {
        [Key]
        [Column("kupon_id")]
        public int KuponId { get; set; }

        [Column("user_id")]
        public int? KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        [Required]
        [Column("yatirilan_tutar", TypeName = "decimal(10,2)")]
        public decimal YatirilanTutar { get; set; }

        [Required]
        [Column("toplam_oran", TypeName = "decimal(10,2)")]
        public decimal ToplamOran { get; set; }

        [Column("olasi_kazanc", TypeName = "decimal(10,2)")]
        public decimal? OlasiKazanc { get; set; }

        [Column("durum")]
        [MaxLength(20)]
        public string Durum { get; set; } = "Bekliyor"; // Bekliyor, Kazandi, Kaybetti

        [Column("oynanma_tarihi")]
        public DateTime OynanmaTarihi { get; set; } = DateTime.UtcNow;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;

        // Bire-Çok İlişki: Bir kuponun birden fazla detayı (maçı) olabilir
        public ICollection<KuponDetayi>? KuponDetaylari { get; set; }
    }
}