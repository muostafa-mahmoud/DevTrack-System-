using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Services;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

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

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }

            var userTrack = await _context.UserTracks
                .Include(ut => ut.Track)
                .FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            
            if (userTrack == null)
            {
                return RedirectToAction("Index", "Assessment");
            }

            var progress = await _progressService.CalculateUserProgressAsync(user.Id);
            
            // Get completed task IDs
            var completedTaskIds = await _context.TaskSubmissions
                .Where(s => s.UserId == user.Id && s.Status == SubmissionStatus.Pass)
                .Select(s => s.TaskId)
                .Distinct()
                .ToListAsync();

            // Get next 5 upcoming tasks from the track that aren't completed
            var upcomingTasks = await _context.EngineeringTasks
                .Include(t => t.Phase)
                .Where(t => t.Phase.TrackId == userTrack.TrackId && !completedTaskIds.Contains(t.Id))
                .OrderBy(t => t.Phase.Order)
                .ThenBy(t => t.Id)
                .Take(5)
                .ToListAsync();

            ViewBag.ProgressPercentage = progress;
            ViewBag.TrackName = userTrack.Track?.Name ?? "General Engineering";
            ViewBag.TrackSlug = userTrack.Track?.Slug;
            
            return View(upcomingTasks);
        }
    }
}
