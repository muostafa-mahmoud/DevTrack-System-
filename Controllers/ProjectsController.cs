using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;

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

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var userTrack = await _context.UserTracks.Include(ut => ut.Track).ThenInclude(t => t.Roadmap).ThenInclude(r => r.Projects).FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            
            if (userTrack == null || userTrack.Track == null || userTrack.Track.Roadmap == null)
            {
                return View(null);
            }

            var projects = await _context.Projects.Where(p => p.RoadmapId == userTrack.Track.Roadmap.Id).ToListAsync();
            return View(projects);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitProject(int projectId, string submissionUrl)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == projectId);
            if (project != null)
            {
                project.SubmissionUrl = submissionUrl;
                project.IsSubmitted = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
