using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;

namespace DevTrackSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var stats = new AdminStatsViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                ActiveTracks = await _context.Tracks.CountAsync(),
                PendingProjectReviews = await _context.ProjectSubmissions.CountAsync(s => s.ReviewStatus == ProjectReviewStatus.UnderReview),
                TotalJobMatches = await _context.JobApplications.CountAsync(),
                TopPerformingCandidates = await _context.UserSkillScores
                    .Include(s => s.User)
                    .OrderByDescending(s => s.SkillScore)
                    .Take(5)
                    .ToListAsync(),
                RecentCheatingFlags = await _context.CheatFlags
                    .Include(f => f.Submission)
                    .ThenInclude(s => s.User)
                    .Where(f => !f.IsResolved)
                    .Take(5)
                    .ToListAsync()
            };

            return View(stats);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            var userTracks = await _context.UserTracks.Include(ut => ut.Track).ToListAsync();
            var submissions = await _context.TaskSubmissions.ToListAsync();
            var skillScores = await _context.UserSkillScores.ToListAsync();

            var viewModel = users.Select(u => new UserManagementViewModel
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                ActiveTrack = userTracks.FirstOrDefault(ut => ut.UserId == u.Id)?.Track?.Name ?? "No Track",
                TotalSubmissions = submissions.Count(s => s.UserId == u.Id),
                ReadinessScore = skillScores.Where(s => s.UserId == u.Id).Average(s => (double?)s.SkillScore) ?? 0
            }).ToList();

            return View(viewModel);
        }

        public async Task<IActionResult> Tracks()
        {
            var tracks = await _context.Tracks.ToListAsync();
            return View(tracks);
        }

        public async Task<IActionResult> ProjectReviews()
        {
            var submissions = await _context.ProjectSubmissions
                .Include(s => s.Project)
                .Include(s => s.User)
                .Where(s => s.ReviewStatus == ProjectReviewStatus.UnderReview)
                .OrderByDescending(s => s.SubmittedAt)
                .ToListAsync();

            return View(submissions);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveProject(int submissionId, double score, string feedback)
        {
            var submission = await _context.ProjectSubmissions.FindAsync(submissionId);
            if (submission == null) return NotFound();

            submission.Score = score;
            submission.ReviewFeedback = feedback;
            submission.ReviewStatus = ProjectReviewStatus.Approved;

            await _context.SaveChangesAsync();
            return RedirectToAction("ProjectReviews");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTrack(int id)
        {
            var track = await _context.Tracks.FindAsync(id);
            if (track != null)
            {
                _context.Tracks.Remove(track);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Tracks");
        }

        [HttpPost]
        public async Task<IActionResult> ResolveFlag(int flagId, bool isValid)
        {
            var flag = await _context.CheatFlags.FindAsync(flagId);
            if (flag != null)
            {
                flag.IsResolved = true;
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true });
        }

        // --- Database Control Dashboard ---

        public async Task<IActionResult> Database()
        {
            var stats = new DatabaseStatsViewModel
            {
                UserCount = await _context.Users.CountAsync(),
                TrackCount = await _context.Tracks.CountAsync(),
                TaskCount = await _context.EngineeringTasks.CountAsync(),
                SubmissionCount = await _context.TaskSubmissions.CountAsync(),
                ProjectCount = await _context.DevProjects.CountAsync(),
                SkillNodeCount = await _context.SkillNodes.CountAsync()
            };

            return View(stats);
        }

        [HttpPost]
        public async Task<IActionResult> ResetDatabase()
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.Database.EnsureCreatedAsync();
            return RedirectToAction("Database");
        }
    }

    public class AdminStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveTracks { get; set; }
        public int PendingProjectReviews { get; set; }
        public int TotalJobMatches { get; set; }
        public List<UserSkillScore> TopPerformingCandidates { get; set; }
        public List<CheatFlag> RecentCheatingFlags { get; set; }
    }

    public class UserManagementViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ActiveTrack { get; set; }
        public int TotalSubmissions { get; set; }
        public double ReadinessScore { get; set; }
    }

    public class DatabaseStatsViewModel
    {
        public int UserCount { get; set; }
        public int TrackCount { get; set; }
        public int TaskCount { get; set; }
        public int SubmissionCount { get; set; }
        public int ProjectCount { get; set; }
        public int SkillNodeCount { get; set; }
    }
}