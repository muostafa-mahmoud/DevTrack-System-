using System;

namespace DevTrackSystem.Models
{
    public enum ProjectReviewStatus
    {
        NotSubmitted,
        UnderReview,
        Approved,
        NeedsRevision,
        Rejected
    }

    /// <summary>
    /// A user's submission for a DevProject, including repo URL, live URL, and review feedback.
    /// </summary>
    public class ProjectSubmission
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ProjectId { get; set; }

        public string RepoUrl { get; set; }
        public string LiveUrl { get; set; }
        public string Notes { get; set; }               // Developer notes / cover letter

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public ProjectReviewStatus ReviewStatus { get; set; } = ProjectReviewStatus.NotSubmitted;
        public string ReviewFeedback { get; set; }       // Reviewer comments
        public double Score { get; set; }                // 0–100
        
        public string ProofUrl { get; set; }             // Loom video, LinkedIn post, or Demo
        public bool IsLate { get; set; }                 // Calculated against project start date

        // Navigation
        public virtual ApplicationUser User { get; set; }
        public virtual DevProject Project { get; set; }
    }
}
