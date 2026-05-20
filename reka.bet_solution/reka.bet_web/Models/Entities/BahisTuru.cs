using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("bahis_turleri")]
    public class BahisTuru
    {
        [Key]
        [Column("tur_id")]
        public int TurId { get; set; }

        [Required]
        [Column("ad")]
        [MaxLength(100)]
        public string Ad { get; set; } = null!;

        [Required]
        [Column("kod")]
        [MaxLength(50)]
        public string Kod { get; set; } = null!;

        [Column("aktif_mi")]
        public bool AktifMi { get; set; } = true;
    }
}