using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Data;
using System.Linq;
using DevTrackSystem.Services;

namespace DevTrackSystem.Controllers
{
    [Authorize] // Only logged-in users can see this
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IProgressService _progressService;

        public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext context, IProgressService progressService)
        {
            _userManager = userManager;
            _context = context;
            _progressService = progressService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            var userTrack = _context.UserTracks.FirstOrDefault(ut => ut.UserId == user.Id);
            var trackName = "None Selected";
            if (userTrack != null)
            {
                var track = _context.Tracks.FirstOrDefault(t => t.Id == userTrack.TrackId);
                if (track != null) trackName = track.Name;
            }

            var userTasks = _context.Tasks.Where(t => t.UserId == user.Id).ToList();
            var totalTasks = userTasks.Count;
            var completedTasks = userTasks.Count(t => t.IsCompleted);

            ViewBag.TrackName = trackName;
            ViewBag.TotalTasks = totalTasks;
            ViewBag.CompletedTasks = completedTasks;
            ViewBag.Progress = await _progressService.CalculateUserProgressAsync(user.Id);

            return View(user);
        }
    }
}