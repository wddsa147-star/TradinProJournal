using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Models
{
    public class TradeImage
    {
        public int Id { get; set; }


        public int TradeId { get; set; }


        public Trade? Trade { get; set; }



        [Required]
        [StringLength(500)]
        public string ImagePath { get; set; } = string.Empty;



        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}