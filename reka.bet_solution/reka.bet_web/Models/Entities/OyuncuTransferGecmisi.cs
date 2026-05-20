using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("oyuncu_transfer_gecmisi")]
    public class OyuncuTransferGecmisi
    {
        [Key]
        [Column("transfer_id")]
        public int TransferId { get; set; }

        [Column("oyuncu_id")]
        public int? OyuncuId { get; set; }

        [ForeignKey("OyuncuId")]
        public Oyuncu? Oyuncu { get; set; }

        [Column("eski_takim_id")]
        public int? EskiTakimId { get; set; }

        [ForeignKey("EskiTakimId")]
        public Takim? EskiTakim { get; set; }

        [Column("yeni_takim_id")]
        public int? YeniTakimId { get; set; }

        [ForeignKey("YeniTakimId")]
        public Takim? YeniTakim { get; set; }

        [Column("transfer_tarihi")]
        public DateTime TransferTarihi { get; set; } = DateTime.UtcNow;

        [Column("aciklama")]
        [MaxLength(255)]
        public string? Aciklama { get; set; }
    }
}