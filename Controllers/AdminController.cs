using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DevTrackSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var stats = new AdminStatsViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                ActiveTracks = await _context.Tracks.CountAsync(),
                TotalSubmissions = await _context.TaskSubmissions.CountAsync(),
                RecentCheatingFlags = await _context.CheatFlags.Include(f => f.Submission).ThenInclude(s => s.User).OrderByDescending(f => f.DetectedAt).Take(5).ToListAsync(),
                TopPerformingCandidates = await _context.UserSkillScores
                    .Include(s => s.User)
                    .OrderByDescending(s => s.SkillScore)
                    .Take(5)
                    .ToListAsync(),
                TotalJobMatches = await _context.JobApplications.CountAsync(),
                PendingProjectReviews = await _context.ProjectSubmissions.CountAsync(s => s.ReviewStatus == ProjectReviewStatus.UnderReview)
            };

            return View(stats);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .Select(u => new UserManagementViewModel
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    ActiveTrack = _context.UserTracks.Where(ut => ut.UserId == u.Id).Select(ut => ut.Track.Name).FirstOrDefault() ?? "None",
                    TotalSubmissions = _context.TaskSubmissions.Count(s => s.UserId == u.Id),
                    ReadinessScore = _context.UserSkillScores.Where(s => s.UserId == u.Id).Any() ? _context.UserSkillScores.Where(s => s.UserId == u.Id).Average(s => s.SkillScore) : 0
                })
                .ToListAsync();

            return View(users);
        }

        public async Task<IActionResult> ProjectReviews()
        {
            var submissions = await _context.ProjectSubmissions
                .Include(s => s.User)
                .Include(s => s.Project)
                .Where(s => s.ReviewStatus == ProjectReviewStatus.UnderReview)
                .OrderBy(s => s.SubmittedAt)
                .ToListAsync();

            return View(submissions);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveProject(int submissionId, double score, string feedback)
        {
            var submission = await _context.ProjectSubmissions.FindAsync(submissionId);
            if (submission == null) return NotFound();

            submission.ReviewStatus = ProjectReviewStatus.Approved;
            submission.Score = score;
            submission.ReviewFeedback = feedback;

            await _context.SaveChangesAsync();
            return RedirectToAction("ProjectReviews");
        }

        public async Task<IActionResult> Tracks()
        {
            var tracks = await _context.Tracks.ToListAsync();
            return View(tracks);
        }

        public IActionResult CreateTrack() => View();

        [HttpPost]
        public async Task<IActionResult> CreateTrack(Track track)
        {
            if (ModelState.IsValid)
            {
                _context.Tracks.Add(track);
                await _context.SaveChangesAsync();
                return RedirectToAction("Tracks");
            }
            return View(track);
        }

        [HttpPost]
        public async Task<IActionResult> ResolveFlag(int flagId, bool isValid)
        {
            var flag = await _context.CheatFlags.FindAsync(flagId);
            if (flag == null) return NotFound();

            _context.CheatFlags.Remove(flag);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }

    public class AdminStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveTracks { get; set; }
        public int TotalSubmissions { get; set; }
        public int TotalJobMatches { get; set; }
        public int PendingProjectReviews { get; set; }
        public List<CheatFlag> RecentCheatingFlags { get; set; }
        public List<UserSkillScore> TopPerformingCandidates { get; set; }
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
}