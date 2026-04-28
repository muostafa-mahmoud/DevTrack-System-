using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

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
            var taskCount = await _context.Tasks.Where(t => t.UserId == userId).CountAsync();
            if (taskCount == 0) return 0;

            var completedTasks = await _context.Tasks.Where(t => t.UserId == userId && t.IsCompleted).CountAsync();
            var userSoftSkills = await _context.UserSoftSkills.Where(s => s.UserId == userId).CountAsync();
            var completedSoftSkills = await _context.UserSoftSkills.Where(s => s.UserId == userId && s.IsCompleted).CountAsync();
            
            // Assume Roadmap has Projects. For simplicity we check if there are global projects joined to roadmap...
            // "completed projects" isn't fully flushed so we will approximate based on tasks mostly here.
            
            int totalItems = taskCount + userSoftSkills;
            if (totalItems == 0) return 0;

            int completedItems = completedTasks + completedSoftSkills;
            
            double percentage = ((double)completedItems / totalItems) * 100;
            return percentage;
        }
    }
}
