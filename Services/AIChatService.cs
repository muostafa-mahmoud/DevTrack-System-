using System.Threading.Tasks;
using System.Collections.Generic;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Linq;
using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace DevTrackSystem.Services
{
    public interface IAIChatService
    {
        Task<string> HandleChatAsync(string userId, string message, ChatMode mode, int? taskId = null);
    }

    public class AIChatService : IAIChatService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGeminiService _geminiService;

        public AIChatService(ApplicationDbContext context, IGeminiService geminiService)
        {
            _context = context;
            _geminiService = geminiService;
        }

        public async Task<string> HandleChatAsync(string userId, string message, ChatMode mode, int? taskId = null)
        {
            var contextData = await GetUserContextAsync(userId, taskId);
            
            string systemInstruction = BuildSystemRole(mode);
            string prompt = BuildPrompt(contextData, message);

            string response = await _geminiService.GenerateTextAsync(prompt, systemInstruction);

            await SaveMessageAsync(userId, mode, message, response, taskId);

            return response;
        }

        private async Task<Dictionary<string, string>> GetUserContextAsync(string userId, int? taskId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            var task = taskId.HasValue ? await _context.EngineeringTasks.FindAsync(taskId.Value) : null;
            var track = await _context.Tracks.FirstOrDefaultAsync(t => _context.UserTracks.Any(ut => ut.UserId == userId && ut.TrackId == t.Id));
            
            var context = new Dictionary<string, string>
            {
                { "user_name", user?.Name ?? "Developer" },
                { "track", track?.Name ?? "General Engineering" }
            };

            if (task != null)
            {
                context.Add("task_title", task.Title);
                context.Add("task_goal", task.Goal);
                context.Add("constraints", task.Constraints);
                context.Add("hidden_tests", task.HiddenTests);
            }

            return context;
        }

        private string BuildSystemRole(ChatMode mode)
        {
            string baseInstructions = "You are DevTrack Mentor, a Principal Software Engineer. RULE 1: NEVER provide the complete solution or full code blocks. RULE 2: Guide the user using Socratic questioning. ";

            return baseInstructions + mode switch
            {
                ChatMode.TaskAssistant => "You are a senior backend mentor. Help the user understand task constraints using Socratic questioning. Reference the specific task constraints provided in context. Never give full solutions.",
                ChatMode.DebugPartner => "You are an expert debugger. Analyze logs and code to find root causes of backend errors. Focus on things like race conditions, memory leaks, or improper async handling.",
                ChatMode.CodeReviewer => "You are a senior engineer performing a PR review. Critique code for security (OWASP), scalability, and Clean Code principles.",
                ChatMode.Interviewer => "You are a technical interviewer. Ask deep follow-up questions about architectural trade-offs based on the user's recent task implementation.",
                ChatMode.Mentor => "You are a career mentor. Provide guidance on industry expectations, resume building, and preparing for system design interviews.",
                _ => "You are a senior software architect mentor."
            };
        }

        private string BuildPrompt(Dictionary<string, string> context, string userMessage)
        {
            string contextStr = JsonSerializer.Serialize(context);
            return $@"CONTEXT: {contextStr}
USER MESSAGE: {userMessage}";
        }

        private async Task SaveMessageAsync(string userId, ChatMode mode, string userMsg, string aiMsg, int? taskId)
        {
            var session = _context.ChatSessions
                .FirstOrDefault(s => s.UserId == userId && s.Mode == mode && s.TaskId == taskId);

            if (session == null)
            {
                session = new ChatSession
                {
                    UserId = userId,
                    Mode = mode,
                    TaskId = taskId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.ChatSessions.Add(session);
                await _context.SaveChangesAsync();
            }

            _context.ChatMessages.Add(new ChatMessage { SessionId = session.Id, Role = "user", Content = userMsg });
            _context.ChatMessages.Add(new ChatMessage { SessionId = session.Id, Role = "assistant", Content = aiMsg });
            
            session.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
