using System;

namespace DevTrackSystem.Models
{
    /// <summary>
    /// Per-user, per-skill scoring record.
    /// Updated after every TaskSubmission by SkillScoringService.
    /// </summary>
    public class UserSkillScore
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int SkillNodeId { get; set; }

        /// <summary>0–100. Based on pass rate, time efficiency, and test score.</summary>
        public double SkillScore { get; set; }

        /// <summary>0–100. Based on variance across last 5 submissions.</summary>
        public double ConfidenceScore { get; set; }

        /// <summary>0–100. Are scores trending upward over time?</summary>
        public double ConsistencyScore { get; set; }

        public int DataPointCount { get; set; }          // Number of submissions that fed this score
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ApplicationUser User { get; set; }
        public virtual SkillNode SkillNode { get; set; }
    }
}
