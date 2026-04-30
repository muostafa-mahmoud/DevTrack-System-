using System;
using System.Linq;
using System.Threading.Tasks;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace DevTrackSystem.Services
{
    public interface IPortfolioService
    {
        Task<string> GenerateReadmeAsync(string userId);
        Task<Portfolio> GetOrCreatePortfolioAsync(string userId);
    }

    public class PortfolioService : IPortfolioService
    {
        private readonly ApplicationDbContext _context;

        public PortfolioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateReadmeAsync(string userId)
        {
            var user = await _context.Users
                .Include(u => u.UserTracks).ThenInclude(ut => ut.Track)
                .FirstOrDefaultAsync(u => u.Id == userId);

            var skillScores = await _context.UserSkillScores
                .Include(s => s.SkillNode)
                .Where(s => s.UserId == userId && s.SkillScore > 70)
                .ToListAsync();

            var projects = await _context.ProjectSubmissions
                .Include(p => p.Project)
                .Where(p => p.UserId == userId && p.ReviewStatus == ProjectReviewStatus.Approved)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine($"# {user.Name}'s Engineering Portfolio");
            sb.AppendLine($"\n> Powered by [DevTrack](https://devtrack.com) - Career Engine for Software Engineers");
            
            sb.AppendLine("\n## 🚀 Skill Heatmap");
            foreach (var score in skillScores)
            {
                string badge = score.SkillScore > 90 ? "Expert" : (score.SkillScore > 80 ? "Advanced" : "Proficient");
                sb.AppendLine($"- **{score.SkillNode.Name}**: {badge} ({Math.Round(score.SkillScore)}%)");
            }

            sb.AppendLine("\n## 🛠️ Featured Projects");
            foreach (var ps in projects)
            {
                sb.AppendLine($"### {ps.Project.Title}");
                sb.AppendLine($"- **Problem**: {ps.Project.ProblemStatement}");
                sb.AppendLine($"- **Repo**: [GitHub]({ps.RepoUrl})");
                sb.AppendLine($"- **Live Demo**: [View Project]({ps.LiveUrl})");
                sb.AppendLine($"- **Score**: {ps.Score}/100");
            }

            sb.AppendLine("\n## 📈 Statistics");
            sb.AppendLine($"- **Total Tasks Completed**: {_context.TaskSubmissions.Count(s => s.UserId == userId && s.Status == SubmissionStatus.Pass)}");
            sb.AppendLine($"- **Engineering Readiness Score**: {Math.Round(user.CompletionPercentage, 1)}%");

            return sb.ToString();
        }

        public async Task<Portfolio> GetOrCreatePortfolioAsync(string userId)
        {
            var portfolio = await _context.Portfolios.FirstOrDefaultAsync(p => p.UserId == userId);
            if (portfolio == null)
            {
                portfolio = new Portfolio { UserId = userId, GeneratedReadme = "Drafting your portfolio..." };
                _context.Portfolios.Add(portfolio);
                await _context.SaveChangesAsync();
            }
            return portfolio;
        }
    }
}
