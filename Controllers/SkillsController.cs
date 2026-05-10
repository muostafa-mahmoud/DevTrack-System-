using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class SkillsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SkillsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? trackId)
        {
            var user = await _userManager.GetUserAsync(User);
            
            if (trackId.HasValue && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var skillNodes = await _context.SkillNodes
                    .Where(s => s.TrackId == trackId.Value)
                    .ToListAsync();

                var dummyScores = skillNodes.Select(s => new UserSkillScore
                {
                    SkillNode = s,
                    SkillNodeId = s.Id,
                    UserId = user.Id,
                    SkillScore = 0,
                    ConfidenceScore = 0,
                    ConsistencyScore = 0
                }).ToList();

                ViewBag.ReadinessScore = 0.0;
                return View(dummyScores);
            }

            var skillScores = await _context.UserSkillScores
                .Include(s => s.SkillNode)
                .Where(s => s.UserId == user.Id)
                .ToListAsync();

            // Calculate Readiness Score
            double readiness = 0;
            if (skillScores.Any())
            {
                readiness = skillScores.Average(s => (s.SkillScore * 0.6) + (s.ConfidenceScore * 0.3) + (s.ConsistencyScore * 0.1));
            }

            ViewBag.ReadinessScore = Math.Round(readiness, 1);
            
            return View(skillScores);
        }
    }
}
