using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Services;
using DevTrackSystem.Models;
using System.Threading.Tasks;
using System.Linq;
using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class CertificationController : Controller
    {
        private readonly ICertificationService _certService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public CertificationController(ICertificationService certService, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _certService = certService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(int? trackId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            
            if (trackId.HasValue && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var track = await _context.Tracks.FindAsync(trackId.Value);
                if (track == null) return NotFound();

                ViewBag.CanCertify = true;
                ViewBag.Cert = new Certification
                {
                    CertificateId = "DEVTRACK-ADMIN-PREVIEW",
                    IssuedAt = System.DateTime.UtcNow,
                    UserId = user.Id,
                    User = user,
                    TrackId = track.Id,
                    Track = track
                };
                ViewBag.TrackName = track.Name;
                return View(user);
            }

            // Get user's active track
            var userTrack = await _context.UserTracks.FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            if (userTrack == null)
            {
                ViewBag.NoTrack = true;
                return View(user);
            }

            int targetTrackId = userTrack.TrackId;
            
            var existingCert = await _context.Certifications
                .Include(c => c.Track)
                .FirstOrDefaultAsync(c => c.UserId == user.Id && c.TrackId == targetTrackId);

            if (existingCert != null)
            {
                ViewBag.CanCertify = true;
                ViewBag.Cert = existingCert;
                return View(user);
            }

            var isEligible = await _certService.IsEligibleForCertificateAsync(user.Id, targetTrackId);
            
            if (!isEligible)
            {
                ViewBag.CanCertify = false;
                // Calculate progress
                var totalTasks = await _context.EngineeringTasks.CountAsync(t => t.Phase.TrackId == targetTrackId);
                var completed = await _context.TaskSubmissions.Where(s => s.UserId == user.Id && s.Status == SubmissionStatus.Pass && s.Task.Phase.TrackId == targetTrackId).Select(s => s.TaskId).Distinct().CountAsync();
                ViewBag.Progress = totalTasks == 0 ? 0 : (completed * 100.0) / totalTasks;
                ViewBag.TrackName = (await _context.Tracks.FindAsync(targetTrackId))?.Name;
                
                return View(user);
            }

            ViewBag.CanCertify = true;
            ViewBag.Cert = null;
            ViewBag.TrackName = (await _context.Tracks.FindAsync(targetTrackId))?.Name;
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Issue()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false, message = "Unauthorized" });

            var userTrack = await _context.UserTracks.FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            if (userTrack == null) return Json(new { success = false, message = "No active track found." });

            try
            {
                var cert = await _certService.IssueCertificateAsync(user.Id, userTrack.TrackId);
                return Json(new { success = true, certId = cert.CertificateId });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
