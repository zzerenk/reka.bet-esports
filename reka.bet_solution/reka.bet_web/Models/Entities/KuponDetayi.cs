using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("kupon_detaylari")]
    public class KuponDetayi
    {
        [Key]
        [Column("detay_id")]
        public int DetayId { get; set; }

        [Column("kupon_id")]
        public int? KuponId { get; set; }

        [ForeignKey("KuponId")]
        public Kupon? Kupon { get; set; }

        [Column("bahis_id")]
        public int? BahisId { get; set; }

        [ForeignKey("BahisId")]
        public MacBahisi? MacBahisi { get; set; }

        [Required]
        [Column("oynanan_oran", TypeName = "decimal(5,2)")]
        public decimal OynananOran { get; set; }

        [Column("sonuc")]
        [MaxLength(20)]
        public string Sonuc { get; set; } = "Bekliyor";
    }
}