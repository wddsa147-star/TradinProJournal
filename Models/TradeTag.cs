using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Models
{
    public class TradeTag
    {
        public int Id { get; set; }


        public int TradeId { get; set; }


        public Trade? Trade { get; set; }



        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}