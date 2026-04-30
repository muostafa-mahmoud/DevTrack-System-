using System;

namespace DevTrackSystem.Models
{
    public enum SubmissionStatus
    {
        Pending,
        Pass,
        Fail,
        FlaggedCheating,
        AwaitingReview
    }

    /// <summary>
    /// Records every attempt a user makes on an EngineeringTask.
    /// Used by SkillScoringService and AntiCheatService.
    /// </summary>
    public class TaskSubmission
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int TaskId { get; set; }

        public string SubmittedCode { get; set; }
        public string Language { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public SubmissionStatus Status { get; set; } = SubmissionStatus.Pending;

        public int TimeTakenMinutes { get; set; }
        public int RetryCount { get; set; } = 0;

        // Evaluation results
        public string TestResultsJson { get; set; }          // JSON: [{test, passed, message}]
        public double Score { get; set; }                    // 0–100
        public int TestsPassed { get; set; }
        public int TotalTests { get; set; }

        // Anti-cheat
        public string AntiCheatFlagsJson { get; set; }       // JSON array of flag types
        public bool IsFlagged { get; set; } = false;

        // Navigation
        public virtual ApplicationUser User { get; set; }
        public virtual EngineeringTask Task { get; set; }
        public virtual CheatFlag CheatFlag { get; set; }
    }
}
