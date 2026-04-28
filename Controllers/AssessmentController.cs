using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class AssessmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private static readonly List<string> Questions = new List<string>
        {
            "Do you enjoy designing user interfaces and visual layouts?",
            "Are you interested in building backend logic, databases, and servers?",
            "Do you like analyzing large datasets to find patterns?"
        };

        public AssessmentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var isLocked = await _context.UserTracks.AnyAsync(ut => ut.UserId == user.Id);
            if (isLocked)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return RedirectToAction("Survey", new { step = 1 });
        }

        [HttpGet]
        public IActionResult Survey(int step)
        {
            if (step < 1 || step > Questions.Count)
            {
                return RedirectToAction("Recommendation");
            }

            ViewBag.CurrentStep = step;
            ViewBag.TotalSteps = Questions.Count;
            ViewBag.Question = Questions[step - 1];
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveAnswer(int step, string question, string answer)
        {
            var user = await _userManager.GetUserAsync(User);
            
            var existingAnswer = await _context.SurveyAnswers
                .FirstOrDefaultAsync(sa => sa.UserId == user.Id && sa.Question == question);

            if (existingAnswer != null)
            {
                existingAnswer.Answer = answer;
            }
            else
            {
                _context.SurveyAnswers.Add(new SurveyAnswer
                {
                    UserId = user.Id,
                    Question = question,
                    Answer = answer
                });
            }

            await _context.SaveChangesAsync();

            if (step >= Questions.Count)
            {
                return RedirectToAction("Recommendation");
            }

            return RedirectToAction("Survey", new { step = step + 1 });
        }

        [HttpGet]
        public async Task<IActionResult> Recommendation()
        {
            var user = await _userManager.GetUserAsync(User);
            var answers = await _context.SurveyAnswers.Where(sa => sa.UserId == user.Id).ToListAsync();
            var tracks = await _context.Tracks.ToListAsync();
            
            var trackScores = tracks.Select(t => new UserTrack
            {
                TrackId = t.Id,
                Track = t,
                MatchScore = CalculateScore(t.Name ?? "", answers),
                UserId = user.Id
            }).OrderByDescending(ut => ut.MatchScore).ToList();

            return View(trackScores);
        }

        private int CalculateScore(string trackName, List<SurveyAnswer> answers)
        {
            int score = 0;
            
            bool isFrontend = answers.Any(a => a.Question.Contains("designing user interfaces") && a.Answer.ToLower() == "yes");
            bool isBackend = answers.Any(a => a.Question.Contains("backend logic") && a.Answer.ToLower() == "yes");
            bool isData = answers.Any(a => a.Question.Contains("analyzing large datasets") && a.Answer.ToLower() == "yes");
            
            if (trackName.Contains("Frontend") && isFrontend) score += 40;
            if (trackName.Contains("Backend") && isBackend) score += 40;
            if (trackName.Contains("Data") && isData) score += 40;
            
            score += new System.Random().Next(10, 50);
            
            return score > 98 ? 98 : score;
        }

        [HttpPost]
        public async Task<IActionResult> LockTrack(int trackId)
        {
            var user = await _userManager.GetUserAsync(User);
            
            var ut = new UserTrack
            {
                UserId = user.Id,
                TrackId = trackId,
                MatchScore = 100
            };
            
            _context.UserTracks.Add(ut);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Roadmap");
        }
    }
}
