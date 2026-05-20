using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("oyuncu_istatistikleri")]
    public class OyuncuIstatistik
    {
        [Key]
        [Column("istatistik_id")]
        public int IstatistikId { get; set; }

        [Column("turnuva_id")]
        public int? TurnuvaId { get; set; }

        [ForeignKey("TurnuvaId")]
        public Turnuva? Turnuva { get; set; }

        [Column("oyuncu_id")]
        public int? OyuncuId { get; set; }

        [ForeignKey("OyuncuId")]
        public Oyuncu? Oyuncu { get; set; }

        [Column("takim_id")]
        public int? TakimId { get; set; }

        [ForeignKey("TakimId")]
        public Takim? Takim { get; set; }

        [Column("oynanan_mac")]
        public int OynananMac { get; set; } = 0;

        [Column("toplam_kill")]
        public int ToplamKill { get; set; } = 0;

        [Column("toplam_death")]
        public int ToplamDeath { get; set; } = 0;

        [Column("toplam_assist")]
        public int ToplamAssist { get; set; } = 0;

        [Column("ortalama_kda", TypeName = "decimal(5,2)")]
        public decimal OrtalamaKda { get; set; } = 0.00m;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}