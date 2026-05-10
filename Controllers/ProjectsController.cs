using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProjectsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? trackId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            int targetTrackId = 0;

            if (trackId.HasValue && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                targetTrackId = trackId.Value;
            }
            else
            {
                var userTrack = await _context.UserTracks
                    .Include(ut => ut.Track)
                    .FirstOrDefaultAsync(ut => ut.UserId == user.Id);
                
                if (userTrack == null)
                {
                    return RedirectToAction("Index", "Assessment");
                }
                targetTrackId = userTrack.TrackId;
            }

            // Get all projects for the track
            var projects = await _context.DevProjects
                .Include(p => p.Submissions.Where(s => s.UserId == user.Id))
                .Where(p => p.TrackId == targetTrackId)
                .OrderBy(p => p.Order)
                .ToListAsync();

            return View(projects);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitProject(int projectId, string repoUrl, string liveUrl, string notes, string proofUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var project = await _context.DevProjects.FindAsync(projectId);
            if (project == null) return NotFound();

            bool isLate = DateTime.UtcNow > project.CreatedAt.AddDays(project.DurationDays);

            var existing = await _context.ProjectSubmissions
                .FirstOrDefaultAsync(s => s.UserId == user.Id && s.ProjectId == projectId);

            if (existing != null)
            {
                existing.RepoUrl = repoUrl;
                existing.LiveUrl = liveUrl;
                existing.Notes = notes;
                existing.ProofUrl = proofUrl;
                existing.IsLate = isLate;
                existing.SubmittedAt = DateTime.UtcNow;
                existing.ReviewStatus = ProjectReviewStatus.UnderReview;
            }
            else
            {
                var submission = new ProjectSubmission
                {
                    UserId = user.Id,
                    ProjectId = projectId,
                    RepoUrl = repoUrl,
                    LiveUrl = liveUrl,
                    Notes = notes,
                    ProofUrl = proofUrl,
                    IsLate = isLate,
                    SubmittedAt = DateTime.UtcNow,
                    ReviewStatus = ProjectReviewStatus.UnderReview
                };
                _context.ProjectSubmissions.Add(submission);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
