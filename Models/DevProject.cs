using System;
using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public enum ProjectTier
    {
        Beginner = 1,
        Intermediate = 2,
        Advanced = 3,
        Expert = 4
    }

    /// <summary>
    /// Production-grade engineering project assigned to a track.
    /// </summary>
    public class DevProject
    {
        public int Id { get; set; }
        public int TrackId { get; set; }
        public int? RoadmapId { get; set; }

        public string Title { get; set; }
        public string ProblemStatement { get; set; }
        
        public string TechStackJson { get; set; }     // JSON array of technologies
        public string FeaturesJson { get; set; }      // JSON array of requirements
        
        public ProjectTier DifficultyTier { get; set; }
        public int DurationDays { get; set; }
        public int Order { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual Track Track { get; set; }
        public virtual Roadmap Roadmap { get; set; }
        public virtual ICollection<ProjectSubmission> Submissions { get; set; } = new List<ProjectSubmission>();
    }
}
