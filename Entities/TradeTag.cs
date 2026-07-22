using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradinProJournal.Core.Entities
{
    [Table("TradeTags")]
    public class TradeTag
    {
        [Key]
        [Column(Order = 0)]
        [Required]
        public int TradeId { get; set; }

        [ForeignKey(nameof(TradeId))]
        public virtual Trade Trade { get; set; } = null!;

        [Key]
        [Column(Order = 1)]
        [Required]
        public int TagId { get; set; }

        [ForeignKey(nameof(TagId))]
        public virtual Tag Tag { get; set; } = null!;
    }
}