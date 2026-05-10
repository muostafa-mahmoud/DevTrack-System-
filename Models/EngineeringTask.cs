using System;
using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public enum TaskDifficulty
    {
        Trivial = 1,
        Easy = 2,
        Medium = 3,
        Hard = 4,
        Expert = 5
    }

    /// <summary>
    /// A real-work engineering task that simulates actual job work.
    /// Tasks must fail if poorly implemented. No tutorial-style prompts.
    /// </summary>
    public class EngineeringTask
    {
        public int Id { get; set; }
        public int PhaseId { get; set; }
        public int? TrackId { get; set; }
        public int? SkillNodeId { get; set; }

        public string Title { get; set; }
        public string Goal { get; set; }
        public string InputDescription { get; set; }          // What the developer receives
        public string ExpectedOutputDescription { get; set; } // Acceptance criteria
        public string Constraints { get; set; }               // JSON array of strings
        public string Hints { get; set; }                     // JSON array of hints
        public string ReferenceSolution { get; set; }         // Code solution
        public string HiddenTests { get; set; }               // JSON array of test definitions
        public string Tags { get; set; }                      // JSON array e.g. ["async", "performance"]
        public string Language { get; set; }                  // e.g. "JavaScript", "C#", "Python"

        public TaskDifficulty Difficulty { get; set; }
        public int EstimatedMinutes { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual TrackPhase Phase { get; set; }
        public virtual Track? Track { get; set; }
        public virtual SkillNode SkillNode { get; set; }
        public virtual ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
    }
}
