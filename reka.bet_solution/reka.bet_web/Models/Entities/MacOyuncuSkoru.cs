using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("mac_oyuncu_skorlari")]
    public class MacOyuncuSkoru
    {
        [Key]
        [Column("skor_id")]
        public int SkorId { get; set; }

        [Column("mac_id")]
        public int? MacId { get; set; }

        [ForeignKey("MacId")]
        public Mac? Mac { get; set; }

        [Column("oyuncu_id")]
        public int? OyuncuId { get; set; }

        [ForeignKey("OyuncuId")]
        public Oyuncu? Oyuncu { get; set; }

        [Column("oynanan_karakter")]
        [MaxLength(50)]
        public string? OynananKarakter { get; set; }

        [Column("kill")]
        public int Kill { get; set; } = 0;

        [Column("death")]
        public int Death { get; set; } = 0;

        [Column("assist")]
        public int Assist { get; set; } = 0;

        [Column("gold_earned")]
        public int? GoldEarned { get; set; }
    }
}