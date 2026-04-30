using System;
namespace DevTrackSystem.Models
{
    public enum CheatFlagType
    {
        AiGenerated,
        StackOverflow,
        InterUserPlagiarism,
        SuspiciouslyFast
    }

    /// <summary>
    /// Records a detected cheating event linked to a TaskSubmission.
    /// Triggers follow-up validation tasks automatically.
    /// </summary>
    public class CheatFlag
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }
        public CheatFlagType FlagType { get; set; }

        /// <summary>0–100 confidence that cheating occurred.</summary>
        public double Confidence { get; set; }

        public string Evidence { get; set; }              // Snippet or reason
        public bool RequiresFollowUp { get; set; } = true;
        public int? FollowUpTaskId { get; set; }          // Assigned follow-up task ID

        public DateTime DetectedAt { get; set; } = DateTime.UtcNow;
        public bool IsResolved { get; set; } = false;
        public string ResolutionNote { get; set; }

        // Navigation
        public virtual TaskSubmission Submission { get; set; }
    }
}
