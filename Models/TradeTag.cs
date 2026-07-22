namespace TradinProJournal.Core.Models
{
    public class TradeTag
    {
        public int TradeId { get; set; }
        public Trade? Trade { get; set; }

        public int TagId { get; set; }
        public Tag? Tag { get; set; }
    }
}