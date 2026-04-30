using System;
using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    /// <summary>
    /// A company registered on the DevTrack hiring platform.
    /// </summary>
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        public string Website { get; set; }
        public string ContactEmail { get; set; }
        public string Description { get; set; }
        public bool IsVerified { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();
    }

    /// <summary>
    /// A job opening posted by a company. Matched to candidates by skill scores.
    /// </summary>
    public class JobPosting
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int? TrackId { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public string RequiredSkillsJson { get; set; }    // JSON: [{skill, minScore}]
        public double MinReadinessScore { get; set; }     // Minimum overall readiness (0–100)
        public string Location { get; set; }
        public bool IsRemote { get; set; }
        public string SalaryRange { get; set; }           // e.g. "$80k–$120k"

        public DateTime PostedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        // Navigation
        public virtual Company Company { get; set; }
        public virtual ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }

    /// <summary>
    /// A developer's application to a JobPosting.
    /// </summary>
    public class JobApplication
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int JobId { get; set; }

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Applied";   // Applied | Reviewed | Shortlisted | Rejected
        public double MatchScore { get; set; }             // Computed at application time

        // Navigation
        public virtual ApplicationUser User { get; set; }
        public virtual JobPosting Job { get; set; }
    }
}
