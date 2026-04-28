using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace DevTrackSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Global Stats for Guest View
            ViewBag.TotalStudents = await _userManager.Users.CountAsync();
            ViewBag.TotalTracks = await _context.Tracks.CountAsync();

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                // Extract only the First Name
                string firstName = user?.Name?.Split(' ')[0] ?? "Developer";
                ViewBag.FirstName = firstName;

                // Calculate Real-time Progress
                var tasks = await _context.Tasks.Where(t => t.UserId == user.Id).ToListAsync();
                double percentage = 0;
                if (tasks.Any())
                {
                    var completed = tasks.Count(t => t.IsCompleted);
                    percentage = (double)completed / tasks.Count * 100;
                }
                else
                {
                    percentage = user?.CompletionPercentage ?? 0;
                }

                ViewBag.UserProgress = Math.Round(percentage, 0);
            }

            return View();
        }
    }
}