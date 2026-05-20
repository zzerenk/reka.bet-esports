using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("puan_durumu")]
    public class PuanDurumu
    {
        [Key]
        [Column("sirala_id")]
        public int SiralaId { get; set; }

        [Column("turnuva_id")]
        public int? TurnuvaId { get; set; }

        [ForeignKey("TurnuvaId")]
        public Turnuva? Turnuva { get; set; }

        [Column("takim_id")]
        public int? TakimId { get; set; }

        [ForeignKey("TakimId")]
        public Takim? Takim { get; set; }

        [Column("grup_adi")]
        [MaxLength(50)]
        public string GrupAdi { get; set; } = "Genel";

        [Column("oynanan_mac")]
        public int OynananMac { get; set; } = 0;

        [Column("galibiyet")]
        public int Galibiyet { get; set; } = 0;

        [Column("maglubiyet")]
        public int Maglubiyet { get; set; } = 0;

        [Column("puan")]
        public int Puan { get; set; } = 0;

        [Column("averaj")]
        public int Averaj { get; set; } = 0;
    }
}