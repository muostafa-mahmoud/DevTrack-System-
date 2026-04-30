using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Data;
using DevTrackSystem.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IProgressService _progressService;

        public ProfileController(UserManager<ApplicationUser> userManager,
                                 ApplicationDbContext context,
                                 IProgressService progressService)
        {
            _userManager = userManager;
            _context = context;
            _progressService = progressService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            ViewBag.IsAdmin = isAdmin;
            ViewBag.JoinDate = "April 2026";

            if (!isAdmin)
            {
                var userTrack = await _context.UserTracks
                    .Include(ut => ut.Track)
                    .FirstOrDefaultAsync(ut => ut.UserId == user.Id);

                ViewBag.TrackName = userTrack?.Track?.Name ?? "General Path";

                var submissions = await _context.TaskSubmissions
                    .Where(s => s.UserId == user.Id)
                    .ToListAsync();

                ViewBag.CompletedTasks = submissions.Count(s => s.Status == SubmissionStatus.Pass);
                
                int totalTasks = 0;
                if (userTrack != null)
                {
                    totalTasks = await _context.EngineeringTasks
                        .CountAsync(t => t.Phase.TrackId == userTrack.TrackId);
                }

                ViewBag.TotalTasks = totalTasks;
                ViewBag.Progress = await _progressService.CalculateUserProgressAsync(user.Id);
                
                ViewBag.TopSkills = await _context.UserSkillScores
                    .Include(s => s.SkillNode)
                    .Where(s => s.UserId == user.Id)
                    .OrderByDescending(s => s.SkillScore)
                    .Take(4)
                    .ToListAsync();

                // Heatmap Data (last 30 days)
                var heatmap = submissions
                    .GroupBy(s => s.SubmittedAt.Date)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .ToList();
                
                ViewBag.HeatmapData = heatmap;
            }

            return View(user);
        }
    }
}