using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Services;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IProgressService _progressService;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IProgressService progressService)
        {
            _context = context;
            _userManager = userManager;
            _progressService = progressService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var userTrack = await _context.UserTracks.Include(ut => ut.Track).FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            
            if (userTrack == null)
            {
                return RedirectToAction("Index", "Assessment");
            }

            var progress = await _progressService.CalculateUserProgressAsync(user.Id);
            
            // Get upcoming tasks
            var upcomingTasks = await _context.Tasks
                .Where(t => t.UserId == user.Id && !t.IsCompleted)
                .OrderBy(t => t.Deadline)
                .Take(5)
                .ToListAsync();

            ViewBag.ProgressPercentage = progress;
            ViewBag.TrackName = userTrack.Track?.Name ?? "General";
            
            return View(upcomingTasks);
        }
    }
}
