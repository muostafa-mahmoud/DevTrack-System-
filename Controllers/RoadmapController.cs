using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using System.Collections.Generic;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class RoadmapController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoadmapController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var userTrack = await _context.UserTracks
                .Include(ut => ut.Track)
                .ThenInclude(t => t.Phases)
                .ThenInclude(p => p.Tasks)
                .FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            
            if (userTrack == null || userTrack.Track == null)
            {
                return RedirectToAction("Index", "Assessment");
            }

            var roadmap = await _context.Roadmaps
                .Include(r => r.Milestones)
                .ThenInclude(m => m.Tasks)
                .FirstOrDefaultAsync(r => r.TrackId == userTrack.TrackId);

            if (roadmap == null) return NotFound("Roadmap not found for this track.");

            // Order phases
            var phases = roadmap.Milestones.OrderBy(m => m.Order).ToList();
            ViewBag.Phases = phases;
            ViewBag.TrackName = userTrack.Track.Name;

            // Get user submissions to show completion
            var completedTaskIds = await _context.TaskSubmissions
                .Where(s => s.UserId == user.Id && s.Status == SubmissionStatus.Pass)
                .Select(s => s.TaskId)
                .Distinct()
                .ToListAsync();
            
            ViewBag.CompletedTaskIds = completedTaskIds;

            return View(roadmap);
        }
    }
}
