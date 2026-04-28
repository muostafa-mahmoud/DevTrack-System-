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
    public class SoftSkillsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SoftSkillsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            
            var softSkills = await _context.SoftSkills.ToListAsync();
            var userSoftSkills = await _context.UserSoftSkills.Where(u => u.UserId == user.Id).ToListAsync();
            
            ViewBag.UserSoftSkills = userSoftSkills;
            
            return View(softSkills);
        }

        [HttpPost]
        public async Task<IActionResult> CompleteSkill(int skillId)
        {
            var user = await _userManager.GetUserAsync(User);
            
            var existing = await _context.UserSoftSkills.FirstOrDefaultAsync(u => u.UserId == user.Id && u.SoftSkillId == skillId);
            if (existing == null)
            {
                _context.UserSoftSkills.Add(new UserSoftSkill
                {
                    UserId = user.Id,
                    SoftSkillId = skillId,
                    IsCompleted = true
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
