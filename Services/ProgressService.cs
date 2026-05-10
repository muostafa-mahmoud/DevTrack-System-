using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using DevTrackSystem.Models;
using System.Collections.Generic;

namespace DevTrackSystem.Services
{
    public class PhaseProgress
    {
        public string Title { get; set; }
        public double Percentage { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalTasks { get; set; }
    }

    public interface IProgressService
    {
        Task<double> CalculateUserProgressAsync(string userId);
        Task<List<PhaseProgress>> GetPhaseProgressAsync(string userId);
    }

    public class ProgressService : IProgressService
    {
        private readonly ApplicationDbContext _context;

        public ProgressService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<double> CalculateUserProgressAsync(string userId)
        {
            var userTrack = await _context.UserTracks
                .Include(ut => ut.Track)
                .FirstOrDefaultAsync(ut => ut.UserId == userId);

            if (userTrack == null) return 0;

            // 1. Calculate Technical Progress
            var trackTasks = await _context.EngineeringTasks
                .Where(t => t.Phase.TrackId == userTrack.TrackId)
                .ToListAsync();

            if (!trackTasks.Any()) return 0;

            var passedTaskIds = await _context.TaskSubmissions
                .Where(s => s.UserId == userId && s.Status == SubmissionStatus.Pass)
                .Select(s => s.TaskId)
                .Distinct()
                .ToListAsync();

            double techProgress = (double)passedTaskIds.Count / trackTasks.Count;

            // 2. Calculate Soft Skill Progress
            var totalSoft = await _context.SoftSkills.CountAsync();
            var completedSoft = await _context.UserSoftSkills
                .Where(s => s.UserId == userId && s.IsCompleted)
                .CountAsync();

            double softProgress = totalSoft > 0 ? (double)completedSoft / totalSoft : 0;

            // Weighted average: 80% tech, 20% soft
            double finalPercentage = ((techProgress * 0.8) + (softProgress * 0.2)) * 100;
            
            return System.Math.Round(finalPercentage, 1);
        }

        public async Task<List<PhaseProgress>> GetPhaseProgressAsync(string userId)
        {
            var userTrack = await _context.UserTracks
                .FirstOrDefaultAsync(ut => ut.UserId == userId);

            if (userTrack == null) return new List<PhaseProgress>();

            var phases = await _context.TrackPhases
                .Where(p => p.TrackId == userTrack.TrackId)
                .OrderBy(p => p.Order)
                .ToListAsync();

            var submissions = await _context.TaskSubmissions
                .Where(s => s.UserId == userId && s.Status == SubmissionStatus.Pass)
                .Select(s => s.TaskId)
                .ToListAsync();

            var result = new List<PhaseProgress>();
            foreach (var phase in phases)
            {
                var phaseTasks = await _context.EngineeringTasks
                    .Where(t => t.PhaseId == phase.Id)
                    .Select(t => t.Id)
                    .ToListAsync();

                int completed = phaseTasks.Count(tid => submissions.Contains(tid));
                int total = phaseTasks.Count;

                result.Add(new PhaseProgress
                {
                    Title = phase.Title,
                    TotalTasks = total,
                    CompletedTasks = completed,
                    Percentage = total > 0 ? (double)completed / total * 100 : 0
                });
            }

            return result;
        }
    }
}
