using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using DevTrackSystem.Services;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly IAIChatService _chatService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public ChatController(IAIChatService chatService, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _chatService = chatService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(ChatMode mode = ChatMode.TaskAssistant, int? taskId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            
            var session = await _context.ChatSessions
                .Include(s => s.Messages)
                .Where(s => s.UserId == user.Id && s.Mode == mode && s.TaskId == taskId)
                .OrderByDescending(s => s.UpdatedAt)
                .FirstOrDefaultAsync();

            ViewBag.Mode = mode;
            ViewBag.TaskId = taskId;

            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromForm] string message, [FromForm] string mode, [FromForm] int? taskId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new { success = false, message = "Message cannot be empty." });
            }

            if (!Enum.TryParse<ChatMode>(mode, out var chatMode))
            {
                chatMode = ChatMode.TaskAssistant;
            }

            try
            {
                var response = await _chatService.HandleChatAsync(user.Id, message, chatMode, taskId);
                return Json(new { success = true, response = response });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
