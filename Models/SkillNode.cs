using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    /// <summary>
    /// A concrete, teachable skill within a track.
    /// Dependencies are stored as a JSON array of other SkillNode IDs,
    /// forming a directed acyclic graph (DAG) — not a linear list.
    /// </summary>
    public class SkillNode
    {
        public int Id { get; set; }
        public int TrackId { get; set; }
        public int? PhaseId { get; set; }                    // Which phase this skill belongs to
        public string Name { get; set; }                     // e.g. "React Hooks"
        public string Description { get; set; }
        public string Category { get; set; }                 // e.g. "Fundamentals", "Intermediate"
        public int DifficultyLevel { get; set; }             // 1–5
        public string DependsOnSkillIds { get; set; }        // JSON array: [1, 3, 7]
        public string ResourceLinks { get; set; }            // JSON array of {title, url} objects
        public int Order { get; set; }                       // Display order within phase

        // Navigation
        public virtual Track Track { get; set; }
        public virtual TrackPhase Phase { get; set; }
        public virtual ICollection<EngineeringTask> Tasks { get; set; } = new List<EngineeringTask>();
        public virtual ICollection<UserSkillScore> UserScores { get; set; } = new List<UserSkillScore>();
    }
}
