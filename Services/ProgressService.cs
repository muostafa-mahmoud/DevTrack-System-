using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using DevTrackSystem.Models;

namespace DevTrackSystem.Services
{
    public interface IProgressService
    {
        Task<double> CalculateUserProgressAsync(string userId);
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
    }
}
