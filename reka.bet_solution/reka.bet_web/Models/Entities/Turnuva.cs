using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("turnuvalar")]
    public class Turnuva
    {
        [Key]
        [Column("turnuva_id")]
        public int TurnuvaId { get; set; }

        [Column("seri_id")]
        public int? SeriId { get; set; }

        [ForeignKey("SeriId")]
        public Seri? Seri { get; set; }

        [Column("organizator_id")]
        public int? OrganizatorId { get; set; }

        [ForeignKey("OrganizatorId")]
        public Organizator? Organizator { get; set; }

        [Column("isim")]
        [MaxLength(100)]
        public string? Isim { get; set; }

        [Required]
        [Column("baslangic_tarihi")]
        public DateTime BaslangicTarihi { get; set; }

        [Required]
        [Column("bitis_tarihi")]
        public DateTime BitisTarihi { get; set; }

        [Column("canli_mi")]
        public bool CanliMi { get; set; } = false;

        [Column("peak_izleyici")]
        public int PeakIzleyici { get; set; } = 0;

        [Column("onay_durumu")]
        [MaxLength(20)]
        public string OnayDurumu { get; set; } = "Onaylandi";

        [Column("aktif_mi")]
        public bool AktifMi { get; set; } = true;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}