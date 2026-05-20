using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("Takimlar")]
    public class Takim
    {
        [Key]
        public int TakimId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Isim { get; set; } = null!;

        [MaxLength(10)]
        public string? Kisaltma { get; set; }

        // DİKKAT: URL yerine doğrudan BLOB (binary) olarak resim verisini tutacak alan
        public byte[]? Logo { get; set; }

        [MaxLength(100)]
        public string? Slug { get; set; }

        [MaxLength(20)]
        public string OnayDurumu { get; set; } = "Onaylandi";

        public bool AktifMi { get; set; } = true;

        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}