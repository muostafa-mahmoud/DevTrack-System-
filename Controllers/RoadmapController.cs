using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class RoadmapController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoadmapController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var userTrack = await _context.UserTracks.Include(ut => ut.Track).ThenInclude(t => t.Roadmap).ThenInclude(r => r.Milestones).FirstOrDefaultAsync(ut => ut.UserId == user.Id);
            
            if (userTrack == null || userTrack.Track == null || userTrack.Track.Roadmap == null)
            {
                return View(null);
            }

            var roadmap = userTrack.Track.Roadmap;
            // We order milestones
            roadmap.Milestones = roadmap.Milestones.OrderBy(m => m.Order).ToList();
            
            // For tasks, we just pass all user tasks to match by Title in the view for simplistic override
            var userTasks = await _context.Tasks.Where(t => t.UserId == user.Id).ToListAsync();
            ViewBag.UserTasks = userTasks;

            return View(roadmap);
        }
        
        [HttpPost]
        public async Task<IActionResult> ToggleTaskAjax(string title, int milestoneId)
        {
            var user = await _userManager.GetUserAsync(User);
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Title == title && t.UserId == user.Id && t.MilestoneId == milestoneId);
            
            if (task == null)
            {
                task = new TaskItem 
                { 
                    UserId = user.Id, 
                    MilestoneId = milestoneId, 
                    Title = title, 
                    IsCompleted = true,
                    Deadline = DateTime.Now.AddDays(7)
                };
                _context.Tasks.Add(task);
            }
            else
            {
                task.IsCompleted = !task.IsCompleted;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, isCompleted = task.IsCompleted });
        }
    }
}
