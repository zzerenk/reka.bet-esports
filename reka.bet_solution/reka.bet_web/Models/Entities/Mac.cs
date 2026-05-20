using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("maclar")]
    public class Mac
    {
        [Key]
        [Column("mac_id")]
        public int MacId { get; set; }

        [Column("turnuva_id")]
        public int? TurnuvaId { get; set; }

        [ForeignKey("TurnuvaId")]
        public Turnuva? Turnuva { get; set; }

        [Column("takim1_id")]
        public int? Takim1Id { get; set; }

        [ForeignKey("Takim1Id")]
        public Takim? Takim1 { get; set; }

        [Column("takim2_id")]
        public int? Takim2Id { get; set; }

        [ForeignKey("Takim2Id")]
        public Takim? Takim2 { get; set; }

        [Column("kazanan_takim_id")]
        public int? KazananTakimId { get; set; }

        [ForeignKey("KazananTakimId")]
        public Takim? KazananTakim { get; set; }

        [Column("mac_durumu")]
        [MaxLength(20)]
        public string MacDurumu { get; set; } = "Baslamadi";

        [Column("onay_durumu")]
        [MaxLength(20)]
        public string OnayDurumu { get; set; } = "Onaylandi";

        [Column("format")]
        [MaxLength(20)]
        public string? Format { get; set; }

        [Column("skor_takim1")]
        public int SkorTakim1 { get; set; } = 0;

        [Column("skor_takim2")]
        public int SkorTakim2 { get; set; } = 0;

        [Required]
        [Column("planlanan_tarih")]
        public DateTime PlanlananTarih { get; set; }

        [Required]
        [Column("baslangic_tarihi")]
        public DateTime BaslangicTarihi { get; set; }

        [Column("bitis_tarihi")]
        public DateTime? BitisTarihi { get; set; }

        [Column("canli_yayin_url")]
        public string? CanliYayinUrl { get; set; }

        [Column("aktif_mi")]
        public bool AktifMi { get; set; } = true;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}