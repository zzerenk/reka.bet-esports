using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
	[Table("mac_bahisleri")]
	public class MacBahisi
	{
		[Key]
		[Column("bahis_id")]
		public int BahisId { get; set; }

		[Column("mac_id")]
		public int? MacId { get; set; }

		[ForeignKey("MacId")]
		public Mac? Mac { get; set; }

		[Column("tur_id")]
		public int? TurId { get; set; }

		[ForeignKey("TurId")]
		public BahisTuru? BahisTuru { get; set; }

		[Required]
		[Column("secenek")]
		[MaxLength(50)]
		public string Secenek { get; set; } = null!;

		[Required]
		[Column("oran", TypeName = "decimal(5,2)")]
		public decimal Oran { get; set; }

		[Column("durum")]
		[MaxLength(20)]
		public string Durum { get; set; } = "Acik";

		[Column("kazanan_secenek")]
		public bool? KazananSecenek { get; set; }

		[Column("olusturulma_tarihi")]
		public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;

		[Column("guncellenme_tarihi")]
		public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
	}
}