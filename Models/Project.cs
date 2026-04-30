using System;
using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public enum ProjectTier
    {
        Beginner = 1,
        Intermediate = 2,
        Advanced = 3
    }

    /// <summary>
    /// A real-job-style project. Feels like actual client work.
    /// Requirements evolve over time via ClientChangelog.
    /// </summary>
    public class DevProject
    {
        public int Id { get; set; }
        public int TrackId { get; set; }
        public int? RoadmapId { get; set; }          // Legacy compat

        public string Title { get; set; }
        public string ProblemStatement { get; set; }  // "The client needs..."
        public ProjectTier DifficultyTier { get; set; }
        public int Order { get; set; }                // Within tier: 1,2,3

        public string FeaturesJson { get; set; }      // JSON array of feature strings
        public string TechStackJson { get; set; }     // JSON array: ["React","Node.js",...]
        public string ConstraintsJson { get; set; }   // JSON array of constraints
        public string ClientChangelogJson { get; set; } // JSON array of {week, change} objects
        public int DurationDays { get; set; } = 14;     // Professional deadline for this project


        // Legacy fields (kept for backward compatibility)
        public string SubmissionUrl { get; set; }
        public bool IsSubmitted { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual Track Track { get; set; }
        public virtual Roadmap Roadmap { get; set; }
        public virtual ICollection<ProjectSubmission> Submissions { get; set; } = new List<ProjectSubmission>();
    }

    /// <summary>Legacy alias so existing code referencing Project still compiles.</summary>
    public class Project : DevProject { }
}