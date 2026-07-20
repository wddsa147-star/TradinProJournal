using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradinProJournal.Models
{
    public class Notification
    {
        public int Id { get; set; }



        // ==========================================
        // USER
        // ==========================================

        [Required]
        public string UserId { get; set; } = string.Empty;



        // ==========================================
        // NOTIFICATION DATA
        // ==========================================

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;



        [StringLength(500)]
        public string Message { get; set; } = string.Empty;



        [StringLength(30)]
        public string Type { get; set; } = "Info";



        // ==========================================
        // STATUS
        // ==========================================

        public bool IsRead { get; set; } = false;



        public bool IsImportant { get; set; } = false;



        // ==========================================
        // LINK
        // ==========================================

        [StringLength(200)]
        public string? Link { get; set; }



        // ==========================================
        // DATE
        // ==========================================

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;



        public DateTime?
            ReadAt { get; set; }
    }
}