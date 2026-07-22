using System;

namespace TradinProJournal.Core.Models
{
    public class TradeScreenshot
    {
        public int Id { get; set; }
        public int TradeId { get; set; }
        public Trade? Trade { get; set; }

        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }

        public string ScreenshotType { get; set; } = "Entry";
        public string? Description { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
    }
}