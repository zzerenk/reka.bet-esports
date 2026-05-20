using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("cuzdan_hareketleri")]
    public class CuzdanHareketi
    {
        [Key]
        [Column("hareket_id")]
        public int HareketId { get; set; }

        [Column("user_id")]
        public int? KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        [Required]
        [Column("islem_tipi")]
        [MaxLength(50)]
        public string IslemTipi { get; set; } = null!;

        [Required]
        [Column("tutar", TypeName = "decimal(10,2)")]
        public decimal Tutar { get; set; }

        [Column("ilgili_kupon_id")]
        public int? IlgiliKuponId { get; set; }

        [ForeignKey("IlgiliKuponId")]
        public Kupon? IlgiliKupon { get; set; }

        [Column("tarih")]
        public DateTime Tarih { get; set; } = DateTime.UtcNow;

        [Column("aciklama")]
        public string? Aciklama { get; set; }
    }
}