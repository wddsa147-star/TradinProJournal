using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Models
{
    public class TradeNote
    {
        public int Id { get; set; }


        public int TradeId { get; set; }


        public Trade? Trade { get; set; }



        [Required]
        [StringLength(1000)]
        public string Note { get; set; } = string.Empty;



        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}