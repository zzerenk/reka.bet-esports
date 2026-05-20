using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("oyunlar")]
    public class Oyun
    {
        [Key]
        [Column("oyun_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // SERIAL değil, manuel ID
        public int OyunId { get; set; }

        [Required]
        [Column("isim")]
        [MaxLength(100)]
        public string Isim { get; set; } = null!;

        [Required]
        [Column("slug")]
        [MaxLength(100)]
        public string Slug { get; set; } = null!;

        [Column("guncel_versiyon")]
        [MaxLength(50)]
        public string? GuncelVersiyon { get; set; }

        [Column("peak_izleyici")]
        public int PeakIzleyici { get; set; } = 0;

        // URL yerine doğrudan resmi tutacak alan
        [Column("logo")]
        public byte[]? Logo { get; set; }
    }
}