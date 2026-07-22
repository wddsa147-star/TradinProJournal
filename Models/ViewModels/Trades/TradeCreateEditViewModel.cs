using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TradinProJournal.Core.ViewModels.Trades
{
    public class TradeCreateEditViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Symbol { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Market { get; set; } = string.Empty;

        [Required]
        public string Direction { get; set; } = "Long"; // Long or Short

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Closed"; // Open, Closed, Cancelled, Partial

        [Required]
        [Range(0.00001, double.MaxValue, ErrorMessage = "Entry price must be greater than zero.")]
        public decimal EntryPrice { get; set; }

        [Range(0.00001, double.MaxValue, ErrorMessage = "Exit price must be greater than zero.")]
        public decimal? ExitPrice { get; set; }

        [Required]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Position size must be greater than zero.")]
        public decimal PositionSize { get; set; }

        public decimal? StopLoss { get; set; }

        public decimal? TakeProfit { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Commission cannot be negative.")]
        public decimal Commission { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Fees cannot be negative.")]
        public decimal Fees { get; set; }

        [Required]
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;

        public DateTime? ExitDate { get; set; }

        public int? StrategyId { get; set; }

        [Range(1, 5)]
        public int ConfidenceLevel { get; set; } = 3;

        [Range(1, 5)]
        public int SetupQuality { get; set; } = 3;

        // Psychology & Journaling
        [StringLength(100)]
        public string? PsychologyStatus { get; set; } // Calm, Fear, Greedy, Disciplined, etc.

        [StringLength(1000)]
        public string? TradeReason { get; set; }

        [StringLength(2000)]
        public string? NoteContent { get; set; }

        [StringLength(2000)]
        public string? LessonLearned { get; set; }

        // Screenshot Handling
        public IFormFile? ScreenshotFile { get; set; }
        public List<IFormFile> ScreenshotFiles { get; set; } = new List<IFormFile>();

        // Select lists for dropdown & multi-select options
        public IEnumerable<SelectListItem> Strategies { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> AvailableTags { get; set; } = new List<SelectListItem>();
        public int[] SelectedTagIds { get; set; } = Array.Empty<int>();

        // Custom Model-Level Validation
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Status.Equals("Closed", StringComparison.OrdinalIgnoreCase))
            {
                if (!ExitPrice.HasValue)
                {
                    yield return new ValidationResult("Exit price is required for closed trades.", new[] { nameof(ExitPrice) });
                }

                if (!ExitDate.HasValue)
                {
                    yield return new ValidationResult("Exit date is required for closed trades.", new[] { nameof(ExitDate) });
                }
                else if (ExitDate.Value < EntryDate)
                {
                    yield return new ValidationResult("Exit date cannot be earlier than the entry date.", new[] { nameof(ExitDate), nameof(EntryDate) });
                }
            }
        }
    }
}