using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Services;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class AssessmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITrackGenerationService _trackGenerationService;

        private static readonly List<string> Questions = new List<string>
        {
            "Do you enjoy designing user interfaces and visual layouts? (Interests: Web/Frontend)",
            "Are you interested in building backend logic, databases, and servers? (Interests: Backend)",
            "Do you like analyzing large datasets to find patterns? (Interests: Data Science/AI)",
            "Are you passionate about systems security and offensive hacking? (Interests: Cybersecurity)",
            "Do you want to build mobile applications for iOS and Android? (Interests: Mobile)",
            "Are you interested in Cloud Infrastructure and DevOps? (Interests: Cloud)",
            "Do you prefer working with C# and .NET? (Tech: .NET)",
            "Do you prefer working with JavaScript and React? (Tech: React)",
            "Do you prefer working with Python for AI/Data? (Tech: Python)",
            "Are you already an experienced engineer looking for advanced topics? (Level: Advanced)",
            "Can you dedicate more than 20 hours a week to learning? (Time: Full-time)"
        };

        public AssessmentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ITrackGenerationService trackGenerationService)
        {
            _context = context;
            _userManager = userManager;
            _trackGenerationService = trackGenerationService;
        }

        public async Task<IActionResult> Index(bool preview = false)
        {
            var user = await _userManager.GetUserAsync(User);
            if (!preview && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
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
            if (user == null) return Challenge();
            
            if (string.IsNullOrEmpty(answer))
            {
                return RedirectToAction("Survey", new { step = step });
            }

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
            if (user == null) return Challenge();

            var answers = await _context.SurveyAnswers.Where(sa => sa.UserId == user.Id).ToListAsync();
            
            var survey = new UserSurvey();
            
            foreach (var a in answers)
            {
                if ("yes".Equals(a.Answer, System.StringComparison.OrdinalIgnoreCase))
                {
                    if (a.Question.Contains("Interests:")) 
                        survey.Interests.Add(a.Question.Split("Interests:")[1].Trim(' ', ')'));
                    
                    if (a.Question.Contains("Tech:")) 
                        survey.PreferredTechnologies.Add(a.Question.Split("Tech:")[1].Trim(' ', ')'));
                    
                    if (a.Question.Contains("Level: Advanced")) 
                        survey.SkillLevel = "Advanced";
                    
                    if (a.Question.Contains("Time: Full-time")) 
                        survey.TimeAvailability = "Full-time";
                }
            }

            // Default career goal based on top interest
            survey.CareerGoal = survey.Interests.FirstOrDefault() != null 
                ? $"Expert {survey.Interests.First()} Engineer" 
                : "Professional Software Engineer";

            var recommendations = await _trackGenerationService.GetRecommendationsAsync(survey);
            return View(recommendations);
        }

        private int CalculateScore(string trackName, List<SurveyAnswer> answers)
        {
            int score = 0;
            
            bool isFrontend = answers.Any(a => a.Question.Contains("designing user interfaces") && "yes".Equals(a.Answer, System.StringComparison.OrdinalIgnoreCase));
            bool isBackend = answers.Any(a => a.Question.Contains("backend logic") && "yes".Equals(a.Answer, System.StringComparison.OrdinalIgnoreCase));
            bool isData = answers.Any(a => a.Question.Contains("analyzing large datasets") && "yes".Equals(a.Answer, System.StringComparison.OrdinalIgnoreCase));
            
            if (trackName.Contains("Frontend") && isFrontend) score += 40;
            if (trackName.Contains("Backend") && isBackend) score += 40;
            if (trackName.Contains("Data") && isData) score += 40;
            
            bool isSecurity = answers.Any(a => a.Question.Contains("systems security") && "yes".Equals(a.Answer, System.StringComparison.OrdinalIgnoreCase));
            if (trackName.Contains("Security") && isSecurity) score += 40;
            
            score += new System.Random().Next(10, 50);
            
            return score > 98 ? 98 : score;
        }

        [HttpPost]
        public async Task<IActionResult> InitializeTrack(string trackName, string level)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // 1. Generate the full track (Phases + Tasks) using AI
            var track = await _trackGenerationService.GenerateFullTrackAsync(trackName, level);

            // 2. Enroll the user in this track
            var ut = new UserTrack
            {
                UserId = user.Id,
                TrackId = track.Id,
                MatchScore = 100
            };
            _context.UserTracks.Add(ut);

            // 3. Set as current active track
            user.SelectedTrackId = track.Id;
            _context.Users.Update(user);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"'{trackName}' track has been successfully synthesized and initialized!";
            return RedirectToAction("Index", "Tasks");
        }
    }
}
