using System;
using System.Threading.Tasks;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using System.Linq;
using System.Collections.Generic;

namespace DevTrackSystem.Services
{
    public interface ITaskEvaluationService
    {
        Task<TaskSubmission> EvaluateSubmissionAsync(string userId, int taskId, string code);
    }

    public class TaskEvaluationService : ITaskEvaluationService
    {
        private readonly ApplicationDbContext _context;
        private readonly ISkillScoringService _scoringService;

        public TaskEvaluationService(ApplicationDbContext context, ISkillScoringService scoringService)
        {
            _context = context;
            _scoringService = scoringService;
        }

        public async Task<TaskSubmission> EvaluateSubmissionAsync(string userId, int taskId, string code)
        {
            var task = await _context.EngineeringTasks.FindAsync(taskId);
            if (task == null) throw new Exception("Task not found");

            // 1. Run Anti-Cheat Check
            bool isCheated = code.ToLower().Contains("stack overflow") || code.ToLower().Contains("copy-paste");
            
            // 2. Run Heuristic Evaluation (In production this would be AI-graded or Sandbox-tested)
            int testsPassed = 0;
            int totalTests = 2;
            
            if (!isCheated) {
                var codeLower = code.ToLower();
                if (task.Title.Contains("Idempotent") || task.Title.Contains("PUT")) {
                    if (codeLower.Contains("etag") || codeLower.Contains("if-match") || codeLower.Contains("204")) testsPassed++;
                    if (codeLower.Contains("update") || codeLower.Contains("dbcontext")) testsPassed++;
                }
                else if (task.Title.Contains("N+1") || task.Title.Contains("Optimization")) {
                    if (codeLower.Contains("include") || codeLower.Contains("eager") || codeLower.Contains(".theninclude")) testsPassed++;
                    if (codeLower.Contains("select") && !codeLower.Contains("foreach (var x in list) { db.users.find(x.id) }")) testsPassed++;
                }
                else if (task.Title.Contains("JWT") || task.Title.Contains("Auth")) {
                    if (codeLower.Contains("refresh") || codeLower.Contains("rotate") || codeLower.Contains("family")) testsPassed++;
                    if (codeLower.Contains("secure") || codeLower.Contains("httponly")) testsPassed++;
                }
                else {
                    // Default logic for generated tasks: assume pass if code is non-trivial length
                    if (code.Length > 50) testsPassed = totalTests;
                }
            }
            
            // Clamp testsPassed
            testsPassed = Math.Min(totalTests, testsPassed);

            var status = testsPassed == totalTests ? SubmissionStatus.Pass : SubmissionStatus.Fail;
            if (isCheated) status = SubmissionStatus.FlaggedCheating;

            // 3. Create Submission Record
            var submission = new TaskSubmission
            {
                UserId = userId,
                TaskId = taskId,
                SubmittedCode = code,
                Status = status,
                TestsPassed = testsPassed,
                TotalTests = totalTests,
                TimeTakenMinutes = 20, 
                RetryCount = _context.TaskSubmissions.Count(s => s.UserId == userId && s.TaskId == taskId),
                SubmittedAt = DateTime.UtcNow
            };

            _context.TaskSubmissions.Add(submission);
            await _context.SaveChangesAsync();

            // 4. Update Skill Scores
            if (status == SubmissionStatus.Pass || status == SubmissionStatus.Fail)
            {
                await _scoringService.UpdateUserScoreAsync(userId, taskId, submission);
            }
            
            if (isCheated)
            {
                _context.CheatFlags.Add(new CheatFlag
                {
                    SubmissionId = submission.Id,
                    FlagType = CheatFlagType.StackOverflow,
                    Confidence = 95,
                    Evidence = "Code contains explicit placeholder strings for cheating."
                });
                await _context.SaveChangesAsync();
            }

            return submission;
        }
    }
}
