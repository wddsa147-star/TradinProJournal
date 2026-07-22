using System;

namespace TradinProJournal.Core.Models
{
    public class ErrorLog
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string Source { get; set; } = string.Empty;

        // Enterprise Diagnostic Properties
        public string? ExceptionType { get; set; }
        public string? CorrelationId { get; set; }
        public string? RequestPath { get; set; }
        public string? HttpMethod { get; set; }
        public string? BrowserInfo { get; set; }
        public string Severity { get; set; } = "Error"; // Error, Warning, Critical
        public bool IsResolved { get; set; } = false;
        public string? ResolutionNote { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}