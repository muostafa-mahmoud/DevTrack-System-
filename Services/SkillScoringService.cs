using System;
using System.Linq;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Threading.Tasks;

namespace DevTrackSystem.Services
{
    public interface ISkillScoringService
    {
        Task UpdateUserScoreAsync(string userId, int taskId, TaskSubmission submission);
    }

    public class SkillScoringService : ISkillScoringService
    {
        private readonly ApplicationDbContext _context;

        public SkillScoringService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task UpdateUserScoreAsync(string userId, int taskId, TaskSubmission submission)
        {
            var task = await _context.EngineeringTasks.FindAsync(taskId);
            if (task == null || task.SkillNodeId == null) return;

            // 1. Calculate Scores based on Formula
            // skill_score = (test_pass_rate * 0.5) + (speed_score * 0.2) + (retry_penalty * 0.3)
            
            double testPassRate = (double)submission.TestsPassed / submission.TotalTests;
            
            // speed_score = 1.0 - (actual_time / (estimated_time * 2.0)), clamped 0-1
            double speedScore = 1.0 - ((double)submission.TimeTakenMinutes / (task.EstimatedMinutes * 2.0));
            speedScore = Math.Max(0, Math.Min(1, speedScore));

            // retry_penalty = 1.0 / (retries + 1)
            double retryPenalty = 1.0 / (submission.RetryCount + 1);

            double finalScore = (testPassRate * 50) + (speedScore * 20) + (retryPenalty * 30);

            // 2. Update or Create UserSkillScore
            var skillScore = _context.UserSkillScores
                .FirstOrDefault(s => s.UserId == userId && s.SkillNodeId == task.SkillNodeId);

            if (skillScore == null)
            {
                skillScore = new UserSkillScore
                {
                    UserId = userId,
                    SkillNodeId = task.SkillNodeId.Value,
                    DataPointCount = 0
                };
                _context.UserSkillScores.Add(skillScore);
            }

            // Simple moving average for SkillScore
            skillScore.SkillScore = ((skillScore.SkillScore * skillScore.DataPointCount) + finalScore) / (skillScore.DataPointCount + 1);
            skillScore.DataPointCount++;
            skillScore.LastUpdated = DateTime.UtcNow;

            // Confidence based on consistency (simplified: increases with data points)
            skillScore.ConfidenceScore = Math.Min(100, skillScore.DataPointCount * 10);

            await _context.SaveChangesAsync();

            // 3. Handle Failure System Logic
            if (submission.Status == SubmissionStatus.Fail && submission.RetryCount >= 2)
            {
                await HandleRepeatedFailureAsync(userId, task.SkillNodeId.Value);
            }
        }

        private async Task HandleRepeatedFailureAsync(string userId, int skillNodeId)
        {
            // Logic: Inject Micro-Tasks or Lock Roadmap
            // For now, we log the event which triggers the system to block progress
            var activity = new UserActivityLog
            {
                UserId = userId,
                Action = "REPEATED_FAILURE",
                EntityType = "SkillNode",
                EntityId = skillNodeId,
                MetadataJson = "{\"action\": \"BLOCK_PROGRESS\", \"reason\": \"3+ failures on related tasks\"}"
            };
            _context.UserActivityLogs.Add(activity);
            await _context.SaveChangesAsync();
        }
    }
}
