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

        public async Task<IActionResult> Index(int? trackId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            int targetTrackId = 0;
            string trackName = "";

            if (trackId.HasValue && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                targetTrackId = trackId.Value;
                var t = await _context.Tracks.FindAsync(targetTrackId);
                if (t == null) return NotFound("Track not found.");
                trackName = t.Name;
            }
            else
            {
                var userTrack = await _context.UserTracks
                    .Include(ut => ut.Track)
                    .FirstOrDefaultAsync(ut => ut.UserId == user.Id);
                
                if (userTrack == null || userTrack.Track == null)
                {
                    return RedirectToAction("Index", "Assessment");
                }
                targetTrackId = userTrack.TrackId;
                trackName = userTrack.Track.Name;
            }

            var roadmap = await _context.Roadmaps
                .Include(r => r.Phases)
                .ThenInclude(m => m.Tasks)
                .FirstOrDefaultAsync(r => r.TrackId == targetTrackId);

            if (roadmap == null) return NotFound("Roadmap not found for this track.");

            // Order phases
            var phases = roadmap.Phases.OrderBy(m => m.Order).ToList();
            ViewBag.Phases = phases;
            ViewBag.TrackName = trackName + (trackId.HasValue ? " (Preview)" : "");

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
