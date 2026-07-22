using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Core.ViewModels.Strategies
{
    public class StrategyCreateEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Strategy name is required.")]
        [StringLength(100, ErrorMessage = "Strategy name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        // Strategy Settings & Plan
        public bool IsActive { get; set; } = true;

        [StringLength(1000, ErrorMessage = "Rules cannot exceed 1000 characters.")]
        public string? Rules { get; set; }

        [StringLength(1000, ErrorMessage = "Entry criteria cannot exceed 1000 characters.")]
        public string? EntryCriteria { get; set; }

        [StringLength(1000, ErrorMessage = "Exit criteria cannot exceed 1000 characters.")]
        public string? ExitCriteria { get; set; }
    }
}