using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using DevTrackSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class HiringController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IJobMatchingService _matchingService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HiringController(ApplicationDbContext context, IJobMatchingService matchingService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _matchingService = matchingService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var allJobs = await _context.JobPostings
                    .Include(j => j.Company)
                    .OrderByDescending(j => j.PostedAt)
                    .Take(20)
                    .ToListAsync();
                
                ViewBag.Applications = new System.Collections.Generic.List<int>();
                return View(allJobs);
            }

            var recommendedJobs = await _matchingService.GetRecommendedJobsAsync(user.Id);
            
            // Get all applications for current user
            ViewBag.Applications = await _context.JobApplications
                .Where(a => a.UserId == user.Id)
                .Select(a => a.JobId)
                .ToListAsync();

            return View(recommendedJobs);
        }

        [HttpPost]
        public async Task<IActionResult> Apply(int jobId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var existing = await _context.JobApplications.AnyAsync(a => a.UserId == user.Id && a.JobId == jobId);
            if (existing) return Json(new { success = false, message = "Already applied." });

            double matchScore = await _matchingService.CalculateMatchScoreAsync(user.Id, jobId);

            var application = new JobApplication
            {
                UserId = user.Id,
                JobId = jobId,
                AppliedAt = DateTime.UtcNow,
                MatchScore = matchScore,
                Status = "Applied"
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            return Json(new { success = true, score = Math.Round(matchScore, 1) });
        }

        // Company Side (Mocked - in production this would be restricted to 'Recruiter' role)
        public async Task<IActionResult> CandidateDashboard()
        {
            var applications = await _context.JobApplications
                .Include(a => a.User)
                .Include(a => a.Job)
                .ThenInclude(j => j.Company)
                .OrderByDescending(a => a.MatchScore)
                .ToListAsync();

            return View(applications);
        }
    }
}
