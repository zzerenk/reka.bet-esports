using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("ligler")]
    public class Lig
    {
        [Key]
        [Column("lig_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LigId { get; set; }

        [Column("oyun_id")]
        public int? OyunId { get; set; }

        [ForeignKey("OyunId")]
        public Oyun? Oyun { get; set; } // Ana nesneye referans

        [Required]
        [Column("isim")]
        [MaxLength(100)]
        public string Isim { get; set; } = null!;

        [Column("slug")]
        [MaxLength(100)]
        public string? Slug { get; set; }

        [Column("logo")]
        public byte[]? Logo { get; set; }

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}