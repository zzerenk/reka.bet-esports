using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("seriler")]
    public class Seri
    {
        [Key]
        [Column("seri_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SeriId { get; set; }

        [Column("lig_id")]
        public int? LigId { get; set; }

        [ForeignKey("LigId")]
        public Lig? Lig { get; set; } // Ana nesneye referans

        [Column("yil")]
        public int? Yil { get; set; }

        [Column("sezon")]
        [MaxLength(100)]
        public string? Sezon { get; set; }

        [Required]
        [Column("baslangic_tarihi")]
        public DateTime BaslangicTarihi { get; set; }

        [Required]
        [Column("bitis_tarihi")]
        public DateTime BitisTarihi { get; set; }

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}