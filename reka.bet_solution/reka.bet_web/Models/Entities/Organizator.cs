using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("organizatorler")]
    public class Organizator
    {
        [Key]
        [Column("organizator_id")]
        public int OrganizatorId { get; set; } // SERIAL (Otomatik artan)

        [Required]
        [Column("isim")]
        [MaxLength(100)]
        public string Isim { get; set; } = null!;

        [Column("logo")]
        public byte[]? Logo { get; set; }

        [Column("website")]
        [MaxLength(255)]
        public string? Website { get; set; }

        [Column("aktif_mi")]
        public bool AktifMi { get; set; } = true;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}