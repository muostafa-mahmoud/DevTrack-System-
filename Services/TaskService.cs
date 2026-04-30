using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DevTrackSystem.Data;
using DevTrackSystem.Models;

namespace DevTrackSystem.Services
{
    public interface ITaskService
    {
        Task<List<EngineeringTask>> GetTasksForUser(string userId);
    }

    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EngineeringTask>> GetTasksForUser(string userId)
        {
            var user = await _context.Users
                .Include(u => u.UserTracks)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) throw new Exception("user_not_found");

            // Use SelectedTrackId or fall back to the first UserTrack
            int? trackId = user.SelectedTrackId ?? user.UserTracks.FirstOrDefault()?.TrackId;

            if (trackId == null)
                throw new Exception("track_not_selected");

            // Calculate current phase based on completed tasks
            var currentPhase = await CalculateUserPhase(userId, trackId.Value);

            // Fetch tasks for the track and the user's current phase (and below)
            return await _context.EngineeringTasks
                .Include(t => t.Phase)
                .Where(t => t.TrackId == trackId || t.Phase.TrackId == trackId)
                .Where(t => (int)t.Phase.Phase <= (int)currentPhase)
                .OrderBy(t => t.Phase.Order)
                .ThenBy(t => t.Difficulty)
                .ToListAsync();
        }

        private async Task<PhaseType> CalculateUserPhase(string userId, int trackId)
        {
            // Simple logic: check completion of Fundamentals to move to Intermediate, etc.
            var fundamentalsPassed = await _context.TaskSubmissions
                .Where(s => s.UserId == userId && s.Status == SubmissionStatus.Pass && s.Task.Phase.Phase == PhaseType.Fundamentals && s.Task.Phase.TrackId == trackId)
                .CountAsync();

            var totalFundamentals = await _context.EngineeringTasks
                .CountAsync(t => (t.TrackId == trackId || t.Phase.TrackId == trackId) && t.Phase.Phase == PhaseType.Fundamentals);

            if (totalFundamentals > 0 && fundamentalsPassed >= totalFundamentals)
            {
                // Check Intermediate
                var intermediatePassed = await _context.TaskSubmissions
                    .Where(s => s.UserId == userId && s.Status == SubmissionStatus.Pass && s.Task.Phase.Phase == PhaseType.Intermediate && s.Task.Phase.TrackId == trackId)
                    .CountAsync();
                
                var totalIntermediate = await _context.EngineeringTasks
                    .CountAsync(t => (t.TrackId == trackId || t.Phase.TrackId == trackId) && t.Phase.Phase == PhaseType.Intermediate);
                
                if (totalIntermediate > 0 && intermediatePassed >= totalIntermediate)
                    return PhaseType.Advanced;
                    
                return PhaseType.Intermediate;
            }

            return PhaseType.Fundamentals;
        }
    }
}
