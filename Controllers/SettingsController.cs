using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public SettingsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string name)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.Name = name;
                await _userManager.UpdateAsync(user);
                TempData["Message"] = "Profile updated successfully.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ResetPath()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Remove all track-related data
                    var userTracks = _context.UserTracks.Where(ut => ut.UserId == user.Id);
                    _context.UserTracks.RemoveRange(userTracks);

                    var submissions = _context.TaskSubmissions.Where(s => s.UserId == user.Id);
                    _context.TaskSubmissions.RemoveRange(submissions);

                    var surveyAnswers = _context.SurveyAnswers.Where(sa => sa.UserId == user.Id);
                    _context.SurveyAnswers.RemoveRange(surveyAnswers);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["Message"] = "Learning path has been reset. You can now start over.";
                    return RedirectToAction("Index", "Assessment");
                }
                catch
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Failed to reset path. Please try again.";
                    return RedirectToAction("Index");
                }
            }
        }
    }
}
