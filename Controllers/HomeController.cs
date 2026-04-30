using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using DevTrackSystem.Services;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace DevTrackSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IProgressService _progressService;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IProgressService progressService)
        {
            _context = context;
            _userManager = userManager;
            _progressService = progressService;
        }

        public async Task<IActionResult> Index()
        {
            // Global Stats for Guest View
            ViewBag.TotalStudents = await _userManager.Users.CountAsync();
            ViewBag.TotalTracks = await _context.Tracks.CountAsync();
            ViewBag.ActiveTasks = await _context.EngineeringTasks.CountAsync();

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                string firstName = user?.Name?.Split(' ')[0] ?? "Admin";
                ViewBag.FirstName = firstName;

                // CHECK ROLE: Admin vs Student
                bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
                ViewBag.IsAdmin = isAdmin;

                if (isAdmin)
                {
                    ViewBag.SystemStatus = "Optimal";
                    ViewBag.EnrollmentCount = await _context.UserTracks.CountAsync();
                    ViewBag.TotalSubmissions = await _context.TaskSubmissions.CountAsync();
                }
                else
                {
                    // Use ProgressService for accurate calculations
                    double progress = await _progressService.CalculateUserProgressAsync(user.Id);
                    ViewBag.UserProgress = Math.Round(progress, 0);

                    var userTrack = await _context.UserTracks.Include(ut => ut.Track).FirstOrDefaultAsync(ut => ut.UserId == user.Id);
                    ViewBag.TrackName = userTrack?.Track?.Name ?? "General Engineering";
                }
            }

            return View();
        }
    }
}