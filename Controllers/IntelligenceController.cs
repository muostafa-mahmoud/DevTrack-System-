using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class IntelligenceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IntelligenceController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // 1. Get user's track slug
            var userTrack = await _context.UserTracks.Include(ut => ut.Track).FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            string trackSlug = userTrack?.Track?.Slug ?? "backend";

            // 2. Get Market Signals for this track
            var marketSignals = await _context.MarketSkillSignals
                .Where(s => s.TrackSlug == trackSlug || string.IsNullOrEmpty(s.TrackSlug))
                .OrderByDescending(s => s.FrequencyScore)
                .ToListAsync();

            // 3. Get User's Skill Scores
            var userSkills = await _context.UserSkillScores
                .Include(s => s.SkillNode)
                .Where(s => s.UserId == user.Id)
                .ToListAsync();

            // 4. Calculate Alignment Gap
            var alignmentItems = new List<AlignmentViewModel>();
            foreach (var signal in marketSignals)
            {
                var userSkill = userSkills.FirstOrDefault(s => s.SkillNode?.Name.Contains(signal.SkillName, StringComparison.OrdinalIgnoreCase) == true);
                alignmentItems.Add(new AlignmentViewModel
                {
                    SkillName = signal.SkillName,
                    MarketDemand = signal.FrequencyScore,
                    UserScore = userSkill?.SkillScore ?? 0,
                    Trend = signal.TrendDirection,
                    Gap = signal.FrequencyScore - (userSkill?.SkillScore ?? 0)
                });
            }

            double overallAlignment = 100;
            if (alignmentItems.Any())
            {
                double averageGap = alignmentItems.Average(a => a.Gap > 0 ? a.Gap : 0);
                overallAlignment = Math.Max(0, 100 - averageGap);
            }

            ViewBag.OverallAlignment = Math.Round(overallAlignment);
            ViewBag.TrackName = userTrack?.Track?.Name ?? "General Path";
            return View(alignmentItems);
        }
    }

    public class AlignmentViewModel
    {
        public string SkillName { get; set; }
        public double MarketDemand { get; set; }
        public double UserScore { get; set; }
        public TrendDirection Trend { get; set; }
        public double Gap { get; set; }
    }
}
