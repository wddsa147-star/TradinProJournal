using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Core.ViewModels.Tags
{
    public class TagCreateEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tag name is required.")]
        [StringLength(50, ErrorMessage = "Tag name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(7, ErrorMessage = "Color code cannot exceed 7 characters.")]
        [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Color must be a valid hex code (e.g., #FF5733).")]
        public string? ColorHex { get; set; }

        // Tag Lifecycle & Organization
        public bool IsActive { get; set; } = true;

        [StringLength(100, ErrorMessage = "Category cannot exceed 100 characters.")]
        public string? Category { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }
    }
}