namespace TradinProJournal.Models
{
    public class ChecklistItem
    {
        public int Id { get; set; }
        public int TradeId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsChecked { get; set; }
        public Trade? Trade { get; set; }
    }
}
