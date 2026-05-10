using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Data;
using DevTrackSystem.Models;
using DevTrackSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITaskEvaluationService _evaluationService;
        private readonly ITaskService _taskService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TasksController(ApplicationDbContext context, ITaskEvaluationService evaluationService, ITaskService taskService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _evaluationService = evaluationService;
            _taskService = taskService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? trackId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            try
            {
                if (trackId.HasValue && await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    var tasks = await _context.EngineeringTasks
                        .Include(t => t.Phase)
                        .Where(t => t.TrackId == trackId || t.Phase.TrackId == trackId)
                        .OrderBy(t => t.Phase.Order)
                        .ThenBy(t => t.Difficulty)
                        .ToListAsync();
                    return View(tasks);
                }

                var userTasks = await _taskService.GetTasksForUser(user.Id);
                return View(userTasks);
            }
            catch (Exception ex)
            {
                if (ex.Message == "track_not_selected")
                {
                    TempData["Warning"] = "Please select an engineering track before accessing the task system.";
                    return RedirectToAction("Index", "Assessment");
                }
                
                throw;
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var task = await _context.EngineeringTasks
                .Include(t => t.Phase)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var submissions = await _context.TaskSubmissions
                .Where(s => s.TaskId == id && s.UserId == user.Id)
                .OrderByDescending(s => s.SubmittedAt)
                .ToListAsync();

            ViewBag.Submissions = submissions;
            return View(task);
        }

        [HttpPost]
        public async Task<IActionResult> Submit(int taskId, string submittedCode)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            try
            {
                var result = await _evaluationService.EvaluateSubmissionAsync(user.Id, taskId, submittedCode);
                return Json(new { 
                    success = true, 
                    status = result.Status.ToString(), 
                    score = result.Score,
                    passed = result.TestsPassed,
                    total = result.TotalTests,
                    isFlagged = result.IsFlagged
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
