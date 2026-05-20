using System.ComponentModel.DataAnnotations.Schema;

namespace reka.bet_web.Models.Entities
{
    [Table("turnuva_takimlari")]
    public class TurnuvaTakimi
    {
        [Column("turnuva_id")]
        public int TurnuvaId { get; set; }

        [ForeignKey("TurnuvaId")]
        public Turnuva Turnuva { get; set; } = null!;

        [Column("takim_id")]
        public int TakimId { get; set; }

        [ForeignKey("TakimId")]
        public Takim Takim { get; set; } = null!;
    }
}