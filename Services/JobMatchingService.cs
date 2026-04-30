using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DevTrackSystem.Services
{
    public interface IJobMatchingService
    {
        Task<double> CalculateMatchScoreAsync(string userId, int jobId);
        Task<List<JobPosting>> GetRecommendedJobsAsync(string userId);
    }

    public class JobMatchingService : IJobMatchingService
    {
        private readonly ApplicationDbContext _context;

        public JobMatchingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<double> CalculateMatchScoreAsync(string userId, int jobId)
        {
            var job = await _context.JobPostings.FindAsync(jobId);
            if (job == null) return 0;

            var userScores = await _context.UserSkillScores
                .Include(s => s.SkillNode)
                .Where(s => s.UserId == userId)
                .ToListAsync();

            if (!userScores.Any()) return 0;

            // 1. Calculate Average Readiness Score
            double avgReadiness = userScores.Average(s => (s.SkillScore * 0.6) + (s.ConfidenceScore * 0.3) + (s.ConsistencyScore * 0.1));

            // 2. Skill-Specific Matching
            var requiredSkills = JsonSerializer.Deserialize<List<SkillRequirement>>(job.RequiredSkillsJson ?? "[]");
            double skillMatchPoints = 0;
            double totalWeight = 0;

            foreach (var req in requiredSkills)
            {
                var userSkill = userScores.FirstOrDefault(s => s.SkillNode.Name.Contains(req.SkillName, StringComparison.OrdinalIgnoreCase));
                if (userSkill != null)
                {
                    double score = (userSkill.SkillScore * 0.6) + (userSkill.ConfidenceScore * 0.4);
                    skillMatchPoints += Math.Min(1, score / req.MinScore);
                }
                totalWeight += 1;
            }

            double skillMatchScore = totalWeight > 0 ? (skillMatchPoints / totalWeight) * 100 : 100;

            // Final Match Score = 40% Global Readiness + 60% Specific Skill Match
            return (avgReadiness * 0.4) + (skillMatchScore * 0.6);
        }

        public async Task<List<JobPosting>> GetRecommendedJobsAsync(string userId)
        {
            var jobs = await _context.JobPostings.Include(j => j.Company).Where(j => j.IsActive).ToListAsync();
            var recommendations = new List<JobMatch>();

            foreach (var job in jobs)
            {
                double score = await CalculateMatchScoreAsync(userId, job.Id);
                if (score >= job.MinReadinessScore)
                {
                    recommendations.Add(new JobMatch { Job = job, Score = score });
                }
            }

            return recommendations.OrderByDescending(r => r.Score).Select(r => r.Job).ToList();
        }

        private class SkillRequirement
        {
            public string SkillName { get; set; }
            public double MinScore { get; set; }
        }

        private class JobMatch
        {
            public JobPosting Job { get; set; }
            public double Score { get; set; }
        }
    }
}
