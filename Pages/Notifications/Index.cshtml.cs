using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TradinProJournal.Models;
using TradinProJournal.Services;

namespace TradinProJournal.Pages.Notifications
{
    [Authorize]
    public class IndexModel : PageModel
    {

        private readonly NotificationService _notificationService;

        private readonly UserManager<ApplicationUser> _userManager;



        public IndexModel(
            NotificationService notificationService,
            UserManager<ApplicationUser> userManager)
        {
            _notificationService = notificationService;
            _userManager = userManager;
        }





        public List<Notification> Notifications { get; set; }
            = new();





        public int UnreadCount { get; set; }





        public async Task<IActionResult> OnGetAsync()
        {

            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
            {
                return NotFound();
            }



            Notifications =
                await _notificationService
                .GetUserNotificationsAsync(
                    user.Id);



            UnreadCount =
                await _notificationService
                .GetUnreadCountAsync(
                    user.Id);



            return Page();
        }






        public async Task<IActionResult>
            OnPostReadAsync(int id)
        {

            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
                return NotFound();



            await _notificationService
                .MarkAsReadAsync(
                    id,
                    user.Id);



            return RedirectToPage();
        }






        public async Task<IActionResult>
            OnPostDeleteAsync(int id)
        {

            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
                return NotFound();



            await _notificationService
                .DeleteAsync(
                    id,
                    user.Id);



            return RedirectToPage();
        }






        public async Task<IActionResult>
            OnPostReadAllAsync()
        {

            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
                return NotFound();



            await _notificationService
                .MarkAllReadAsync(
                    user.Id);



            return RedirectToPage();
        }

    }
}