using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TradinProJournal.Core.ViewModels.Trades
{
    public class TradeCreateEditViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Symbol { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Market { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Direction { get; set; } = "Long"; // Long / Short

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Closed"; // Open, Closed, Cancelled, Partial

        [Range(0.00000001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Entry price must be greater than zero.")]
        public decimal EntryPrice { get; set; }

        [Range(0.0, double.MaxValue, ErrorMessage = "Exit price cannot be negative.")]
        public decimal? ExitPrice { get; set; }

        public decimal? StopLoss { get; set; }
        public decimal? TakeProfit { get; set; }
        public decimal Commission { get; set; }

        [Required]
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;

        public DateTime? ExitDate { get; set; }

        public int? StrategyId { get; set; }

        [StringLength(1000)]
        public string? TradeReason { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        [StringLength(2000)]
        public string? LessonLearned { get; set; }

        [StringLength(500)]
        public string? Setup { get; set; }

        [StringLength(50)]
        public string? PsychologyStatus { get; set; }

        [Range(1, 5, ErrorMessage = "Mood score must be between 1 and 5.")]
        public int MoodScore { get; set; } = 3;

        public IFormFile? ScreenshotFile { get; set; }
        public List<IFormFile> ScreenshotFiles { get; set; } = new List<IFormFile>();
        public List<string> ExistingScreenshots { get; set; } = new List<string>();

        public List<int> SelectedTagIds { get; set; } = new List<int>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Status.Equals("Closed", StringComparison.OrdinalIgnoreCase) || 
                Status.Equals("Partial", StringComparison.OrdinalIgnoreCase))
            {
                if (!ExitPrice.HasValue || ExitPrice.Value <= 0)
                {
                    yield return new ValidationResult(
                        "Exit price is required and must be greater than zero for closed or partially closed trades.", 
                        new[] { nameof(ExitPrice) });
                }

                if (!ExitDate.HasValue)
                {
                    yield return new ValidationResult(
                        "Exit date is required for closed or partially closed trades.", 
                        new[] { nameof(ExitDate) });
                }
                else if (ExitDate.Value < EntryDate)
                {
                    yield return new ValidationResult(
                        "Exit date cannot be earlier than the entry date.", 
                        new[] { nameof(ExitDate) });
                }
            }
        }
    }
}