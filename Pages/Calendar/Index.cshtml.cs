using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TradinProJournal.Models;
using TradinProJournal.Services;

namespace TradinProJournal.Pages.Calendar
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly CalendarService _calendarService;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(CalendarService calendarService, UserManager<IdentityUser> userManager)
        {
            _calendarService = calendarService;
            _userManager = userManager;
        }

        [BindProperty(SupportsGet = true)]
        public int Year { get; set; } = DateTime.UtcNow.Year;

        [BindProperty(SupportsGet = true)]
        public int Month { get; set; } = DateTime.UtcNow.Month;

        public CalendarMonthViewModel MonthData { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (Year < 2000 || Year > 2100) Year = DateTime.UtcNow.Year;
            if (Month < 1 || Month > 12) Month = DateTime.UtcNow.Month;

            MonthData = await _calendarService.GetMonthDataAsync(userId, Year, Month);
            return Page();
        }
    }
}