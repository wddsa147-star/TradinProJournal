using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Models
{
    public class ErrorLog
    {
        public int Id { get; set; }



        // ==========================================
        // ERROR INFORMATION
        // ==========================================

        [Required]
        [StringLength(100)]
        public string ErrorType { get; set; } = string.Empty;



        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;



        [StringLength(3000)]
        public string? StackTrace { get; set; }



        // ==========================================
        // USER / REQUEST
        // ==========================================

        public string? UserId { get; set; }



        [StringLength(500)]
        public string? RequestPath { get; set; }



        [StringLength(50)]
        public string? RequestMethod { get; set; }



        // ==========================================
        // STATUS
        // ==========================================

        public bool IsResolved { get; set; }
            = false;



        // ==========================================
        // DATE
        // ==========================================

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}