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
            var tracks = await _context.Tracks.Include(t => t.Roadmap).ThenInclude(r => r.Milestones).ToListAsync();
            var users = await _userManager.Users.ToListAsync();
            var userTracks = await _context.UserTracks.Include(ut => ut.Track).ToListAsync();
            
            ViewBag.Tracks = tracks;
            ViewBag.Users = users;
            ViewBag.UserTracks = userTracks;
            
            return View();
        }
    }
}
