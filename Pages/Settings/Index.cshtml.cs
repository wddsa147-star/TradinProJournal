using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;

namespace TradinProJournal.Pages.Settings
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;


        public IndexModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        // Used by Settings.cshtml
        public string? UserName { get; set; }

        public string? Email { get; set; }


        public UserSettings Settings { get; set; } = new UserSettings();



        public async Task<IActionResult> OnGetAsync()
        {
            var user =
                await _userManager.GetUserAsync(User);


            if (user == null)
            {
                return Challenge();
            }


            UserName = user.UserName;

            Email = user.Email;



            var settings =
                await _context.UserSettings
                .FirstOrDefaultAsync(x =>
                    x.UserId == user.Id);



            if (settings == null)
            {
                settings = new UserSettings
                {
                    UserId = user.Id,

                    AutoBackup = false,

                    AutoCalculateRisk = true,

                    BackupFrequencyDays = 7,

                    CompactView = false,

                    CreatedAt = DateTime.UtcNow
                };


                _context.UserSettings.Add(settings);

                await _context.SaveChangesAsync();
            }



            Settings = settings;


            return Page();
        }



        public async Task<IActionResult> OnPostAsync()
        {

            var user =
                await _userManager.GetUserAsync(User);



            if (user == null)
            {
                return Challenge();
            }



            var settings =
                await _context.UserSettings
                .FirstOrDefaultAsync(x =>
                    x.UserId == user.Id);



            if (settings == null)
            {
                settings = new UserSettings
                {
                    UserId = user.Id
                };


                _context.UserSettings.Add(settings);
            }



            settings.AutoBackup =
                Request.Form["Settings.AutoBackup"].Count > 0;


            settings.AutoCalculateRisk =
                Request.Form["Settings.AutoCalculateRisk"].Count > 0;


            settings.CompactView =
                Request.Form["Settings.CompactView"].Count > 0;



            if (int.TryParse(
                Request.Form["Settings.BackupFrequencyDays"],
                out int days))
            {
                settings.BackupFrequencyDays = days;
            }



            await _context.SaveChangesAsync();



            return RedirectToPage();
        }
    }
}