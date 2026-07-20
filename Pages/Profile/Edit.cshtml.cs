using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TradinProJournal.Models;

namespace TradinProJournal.Pages.Profile
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public EditModel(
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _environment = environment;
        }

        public ApplicationUser CurrentUser { get; set; } = new();

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            [Display(Name = "Full Name")]
            public string FullName { get; set; } = "";

            public string Country { get; set; } = "";

            [Display(Name = "Preferred Market")]
            public string PreferredMarket { get; set; } = "Forex";

            public string Currency { get; set; } = "USD";

            [Display(Name = "Theme")]
            public string PreferredTheme { get; set; } = "Light";

            [Phone]
            [Display(Name = "Phone Number")]
            public string? PhoneNumber { get; set; }

            public IFormFile? ProfilePhoto { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return NotFound();

            CurrentUser = user;

            Input.FullName = user.FullName;
            Input.Country = user.Country;
            Input.PreferredMarket = user.PreferredMarket;
            Input.Currency = user.Currency;
            Input.PreferredTheme = user.PreferredTheme;
            Input.PhoneNumber = user.PhoneNumber;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return NotFound();

            CurrentUser = user;

            user.FullName = Input.FullName;
            user.Country = Input.Country;
            user.PreferredMarket = Input.PreferredMarket;
            user.Currency = Input.Currency;
            user.PreferredTheme = Input.PreferredTheme;
            user.PhoneNumber = Input.PhoneNumber;

            // Profile Photo Upload
            if (Input.ProfilePhoto != null)
            {
                var extension = Path.GetExtension(Input.ProfilePhoto.FileName).ToLower();

                string[] allowed =
                {
                    ".jpg",
                    ".jpeg",
                    ".png"
                };

                if (!allowed.Contains(extension))
                {
                    ModelState.AddModelError("", "Only JPG and PNG images are allowed.");
                    return Page();
                }

                var folder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "profiles");

                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString() + extension;

                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Input.ProfilePhoto.CopyToAsync(stream);
                }

                user.ProfileImage = "/uploads/profiles/" + fileName;
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return Page();
            }

            TempData["Success"] = "Profile updated successfully.";

            return RedirectToPage("/Profile/Index");
        }
    }
}